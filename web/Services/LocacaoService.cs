using System.Data;
using Dapper;
using Locadora.Banco;
using Locadora.Models;

namespace Locadora.Services;

/// <summary>As regras da loja. Os números ficam aqui em cima, então mudar uma regra é mudar uma linha.</summary>
public class LocacaoService(BancoDeDados banco)
{
    public const decimal Valor = 25;          // o mesmo preço da versão de console
    public const decimal MultaPorDia = 5;
    public const decimal MultaMaxima = 100;   // para a multa nunca custar mais que uma fita nova
    public const int MaximoPorCliente = 3;

    public static int DiasDeAtraso(DateOnly prevista, DateOnly devolucao) => Math.Max(0, devolucao.DayNumber - prevista.DayNumber);

    public static decimal Multa(DateOnly prevista, DateOnly devolucao) => Math.Min(DiasDeAtraso(prevista, devolucao) * MultaPorDia, MultaMaxima);

    public static int Idade(DateOnly nascimento, DateOnly hoje)
    {
        var anos = hoje.Year - nascimento.Year;
        return nascimento > hoje.AddYears(-anos) ? anos - 1 : anos; // ainda não fez aniversário este ano
    }

    public async Task<int> AlugarAsync(LocacaoPedido p, DateOnly hoje)
    {
        await using var con = await banco.AbrirAsync();
        // ReadCommitted: depois de esperar a vez, a conta das cópias enxerga o que o outro atendente acabou de gravar.
        await using var t = await con.BeginTransactionAsync(IsolationLevel.ReadCommitted);

        // FOR UPDATE segura a linha. Se dois atendentes pedirem a última fita, o segundo espera e recebe o aviso.
        var filme = await con.QuerySingleOrDefaultAsync<Filme>("SELECT * FROM filmes WHERE id = @FilmeId FOR UPDATE", p, t) ?? throw RegraException.NaoEncontrado("Filme");
        var cliente = await con.QuerySingleOrDefaultAsync<Cliente>("SELECT * FROM clientes WHERE id = @ClienteId FOR UPDATE", p, t) ?? throw RegraException.NaoEncontrado("Cliente");

        if (Idade(cliente.Nascimento, hoje) < filme.Classificacao)
            throw new RegraException($"Este filme é para maiores de {filme.Classificacao} anos.");

        var fora = await con.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM locacoes WHERE filme_id = @FilmeId AND devolvida_em IS NULL", p, t);
        if (fora >= filme.Copias) throw new RegraException("Todas as cópias deste filme estão alugadas.");

        var comEle = (await con.QueryAsync<DateOnly>("SELECT prevista FROM locacoes WHERE cliente_id = @ClienteId AND devolvida_em IS NULL", p, t)).ToList();
        if (comEle.Any(prevista => prevista < hoje)) throw new RegraException($"{cliente.Nome} tem filme atrasado. Receba a devolução primeiro.");
        if (comEle.Count >= MaximoPorCliente) throw new RegraException($"{cliente.Nome} já está com {MaximoPorCliente} filmes.");

        var id = await con.ExecuteScalarAsync<int>("""
            INSERT INTO locacoes (filme_id, cliente_id, atendente_id, alugada_em, prevista, valor)
            VALUES (@FilmeId, @ClienteId, @AtendenteId, @hoje, @prevista, @Valor);
            SELECT LAST_INSERT_ID();
            """, new { p.FilmeId, p.ClienteId, p.AtendenteId, hoje, prevista = hoje.AddDays(p.Dias), Valor }, t);
        await t.CommitAsync();
        return id;
    }

    /// <summary>Recebe o filme de volta e devolve o valor da multa.</summary>
    public async Task<decimal> DevolverAsync(int id, DateOnly hoje)
    {
        await using var con = await banco.AbrirAsync();
        var prevista = await con.QuerySingleOrDefaultAsync<DateOnly?>("SELECT prevista FROM locacoes WHERE id = @id", new { id }) ?? throw RegraException.NaoEncontrado("Locação");
        var multa = Multa(prevista, hoje);
        // "devolvida_em IS NULL" no WHERE: clicar duas vezes não cobra duas multas.
        var mudou = await con.ExecuteAsync("UPDATE locacoes SET devolvida_em = @hoje, multa = @multa WHERE id = @id AND devolvida_em IS NULL", new { id, hoje, multa });
        return mudou > 0 ? multa : throw new RegraException("Este filme já foi devolvido.");
    }

    public async Task<bool> AlterarFilmeAsync(int id, FilmePedido p)
    {
        await using var con = await banco.AbrirAsync();
        await using var t = await con.BeginTransactionAsync(IsolationLevel.ReadCommitted);
        if (await con.QuerySingleOrDefaultAsync<int?>("SELECT id FROM filmes WHERE id = @id FOR UPDATE", new { id }, t) is null) return false;
        var fora = await con.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM locacoes WHERE filme_id = @id AND devolvida_em IS NULL", new { id }, t);
        if (p.Copias < fora) throw new RegraException($"{fora} cópias estão alugadas. O total não pode ser menor que isso.");
        var dados = new DynamicParameters(p);
        dados.Add("id", id);
        await con.ExecuteAsync("UPDATE filmes SET titulo = @Titulo, genero = @Genero, ano = @Ano, diretor = @Diretor, duracao_min = @DuracaoMin, classificacao = @Classificacao, copias = @Copias WHERE id = @id", dados, t);
        await t.CommitAsync();
        return true;
    }
}
