using Dapper;
using Locadora.Banco;
using Locadora.Models;

namespace Locadora.Repositories;

public class LocacaoRepository(BancoDeDados banco)
{
    /// <summary>abertas = true traz o que está na rua; false traz o que já voltou.</summary>
    public async Task<IEnumerable<Locacao>> ListarAsync(bool abertas)
    {
        await using var con = await banco.AbrirAsync();
        return await con.QueryAsync<Locacao>($"""
            SELECT l.id, f.titulo AS filme, c.nome AS cliente, c.telefone, a.nome AS atendente, l.alugada_em, l.prevista, l.devolvida_em, l.valor, l.multa
            FROM locacoes l
            JOIN filmes f ON f.id = l.filme_id
            JOIN clientes c ON c.id = l.cliente_id
            JOIN atendentes a ON a.id = l.atendente_id
            WHERE l.devolvida_em IS {(abertas ? "NULL" : "NOT NULL")}
            ORDER BY {(abertas ? "l.prevista, l.id" : "l.devolvida_em DESC, l.id DESC LIMIT 200")}
            """);
    }

    public async Task<object> PainelAsync()
    {
        await using var con = await banco.AbrirAsync();
        var numeros = await con.QuerySingleAsync("""
            SELECT (SELECT COALESCE(SUM(copias), 0) FROM filmes) AS fitas,
                   (SELECT COUNT(*) FROM locacoes WHERE devolvida_em IS NULL) AS na_rua,
                   (SELECT COUNT(*) FROM locacoes WHERE devolvida_em IS NULL AND prevista < CURDATE()) AS atrasadas,
                   (SELECT COALESCE(SUM(valor + multa), 0) FROM locacoes) AS faturado
            """);
        var filmes = await con.QueryAsync("""
            SELECT f.titulo, COUNT(*) AS vezes FROM locacoes l JOIN filmes f ON f.id = l.filme_id
            GROUP BY f.id, f.titulo ORDER BY vezes DESC, f.titulo LIMIT 6
            """);
        var generos = await con.QueryAsync("""
            SELECT f.genero, SUM(l.valor + l.multa) AS total FROM locacoes l JOIN filmes f ON f.id = l.filme_id
            GROUP BY f.genero ORDER BY total DESC
            """);
        return new { fitas = (int)numeros.fitas, naRua = (int)numeros.na_rua, atrasadas = (int)numeros.atrasadas, faturado = (decimal)numeros.faturado, filmes, generos };
    }
}
