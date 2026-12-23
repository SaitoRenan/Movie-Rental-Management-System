using System.Net;
using System.Net.Http.Json;

namespace Locadora.Testes;

public class ApiTests : ProgramaDeTeste
{
    private static readonly string[] Cpfs = ["529.982.247-25", "111.444.777-35", "123.456.789-09"];

    private Task<int> Filme(string titulo = "Matrix", int copias = 1, int classificacao = 0) =>
        Criar("filmes", new { titulo, genero = "Ação", ano = 1999, diretor = "Wachowski", duracaoMin = 136, classificacao, copias });
    private Task<int> Cliente(int n = 0, string nascimento = "1990-01-01") =>
        Criar("clientes", new { nome = "Cliente " + n, cpf = Cpfs[n], nascimento, telefone = "(69) 90000-0000", endereco = "Rua A, 1" });
    private Task<int> Atendente() => Criar("atendentes", new { nome = "Bia", cpf = Cpfs[2], telefone = "(69) 90000-0001", salario = 2000 });

    private async Task<int> Sobram(int filme) => (await Ler("filmes")).EnumerateArray().Single(f => f.GetProperty("id").GetInt32() == filme).GetProperty("disponiveis").GetInt32();

    [Fact]
    public async Task Aluga_devolve_e_a_fita_volta_para_a_prateleira()
    {
        var (filme, cliente, atendente) = (await Filme(), await Cliente(), await Atendente());
        var pedido = new { filmeId = filme, clienteId = cliente, atendenteId = atendente, dias = 3 };
        var id = await Criar("locacoes", pedido);

        Assert.Equal(0, await Sobram(filme));
        var salva = (await Ler("locacoes")).EnumerateArray().Single();
        Assert.Equal(25, salva.GetProperty("valor").GetDecimal());
        Assert.Equal(DateTime.Today.AddDays(3).ToString("yyyy-MM-dd"), salva.GetProperty("prevista").GetString());
        Assert.Contains("Todas as cópias", await Recusa("locacoes", pedido));

        (await Admin.PostAsync($"/api/locacoes/{id}/devolucao", null)).EnsureSuccessStatusCode();
        Assert.Equal(1, await Sobram(filme));
        Assert.Equal(HttpStatusCode.Conflict, (await Admin.PostAsync($"/api/locacoes/{id}/devolucao", null)).StatusCode); // duas vezes não
        Assert.Equal(1, (await Ler("locacoes?abertas=false")).GetArrayLength());
        Assert.Equal(HttpStatusCode.Conflict, (await Admin.DeleteAsync($"/api/filmes/{filme}")).StatusCode); // tem histórico
    }

    [Fact]
    public async Task Dois_atendentes_e_uma_fita_so()
    {
        var (filme, atendente) = (await Filme(copias: 2), await Atendente());
        int[] clientes = [await Cliente(0), await Cliente(1)];
        var respostas = await Task.WhenAll(Enumerable.Range(0, 8).Select(i => Admin.PostAsJsonAsync("/api/locacoes", new { filmeId = filme, clienteId = clientes[i % 2], atendenteId = atendente })));
        Assert.Equal(2, respostas.Count(r => r.StatusCode == HttpStatusCode.Created)); // nunca mais do que as duas cópias
        Assert.Equal(0, await Sobram(filme));
    }

    [Fact]
    public async Task Limites_do_cliente()
    {
        var (adulto, atendente) = (await Cliente(), await Atendente());
        var crianca = await Cliente(1, DateTime.Today.AddYears(-12).ToString("yyyy-MM-dd"));
        object Pedido(int filme, int cliente) => new { filmeId = filme, clienteId = cliente, atendenteId = atendente };

        Assert.Contains("maiores de 16", await Recusa("locacoes", Pedido(await Filme("Proibido", classificacao: 16), crianca)));
        await Criar("locacoes", Pedido(await Filme("Doze anos", classificacao: 12), crianca));

        for (var i = 0; i < 3; i++) await Criar("locacoes", Pedido(await Filme("Filme " + i), adulto));
        Assert.Contains("já está com 3", await Recusa("locacoes", Pedido(await Filme("Quarto"), adulto)));
    }

    [Fact]
    public async Task Cadastros_conferem_os_dados()
    {
        var filme = await Filme(copias: 2);
        object Dados(string genero = "Ação", int copias = 2, string titulo = "Outro") => new { titulo, genero, ano = 1999, diretor = "X", duracaoMin = 90, classificacao = 0, copias };
        Assert.Contains("gênero", await Recusa("filmes", Dados(genero: "Faroeste"), HttpStatusCode.BadRequest));
        Assert.Contains("cópia", await Recusa("filmes", Dados(copias: 0), HttpStatusCode.BadRequest));
        Assert.Contains("Já existe", await Recusa("filmes", Dados(titulo: "matrix")));
        Assert.Equal("Confira o CPF.", await Recusa("clientes", new { nome = "Zé", cpf = "123", nascimento = "1990-01-01", telefone = "1", endereco = "x" }, HttpStatusCode.BadRequest));

        // Com uma fita na rua, a loja não pode dizer que tem menos de uma.
        var (cliente, atendente) = (await Cliente(0), await Atendente());
        await Criar("locacoes", new { filmeId = filme, clienteId = cliente, atendenteId = atendente });
        await Criar("locacoes", new { filmeId = filme, clienteId = await Cliente(1), atendenteId = atendente });
        Assert.Equal(HttpStatusCode.Conflict, (await Admin.PutAsJsonAsync($"/api/filmes/{filme}", Dados(copias: 1))).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await Admin.PutAsJsonAsync($"/api/filmes/{filme}", Dados(copias: 5, titulo: "Robert'); DROP TABLE filmes;--"))).StatusCode);
        Assert.Equal(3, await Sobram(filme));
    }

    [Fact]
    public async Task Visitante_ve_a_prateleira_e_mais_nada()
    {
        Assert.Equal(HttpStatusCode.OK, (await Visitante.GetAsync("/api/filmes")).StatusCode);
        foreach (var privado in new[] { "clientes", "atendentes", "locacoes", "painel" })
            Assert.Equal(HttpStatusCode.Unauthorized, (await Visitante.GetAsync("/api/" + privado)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await Visitante.DeleteAsync("/api/filmes/1")).StatusCode);
    }
}

public class DadosDeExemploTests() : ProgramaDeTeste(exemplo: true)
{
    [Fact]
    public async Task A_loja_abre_com_filme_na_rua_e_um_atrasado()
    {
        Assert.Equal(22, (await Ler("filmes")).GetArrayLength());
        var abertas = (await Ler("locacoes")).EnumerateArray().ToList();
        Assert.Equal(5, abertas.Count);

        // Joel levou Whiplash há 7 dias, com prazo de 3: são 4 dias de atraso e 20 reais de multa.
        var atrasada = Assert.Single(abertas, l => l.GetProperty("diasDeAtraso").GetInt32() > 0);
        Assert.Equal((4, 20m), (atrasada.GetProperty("diasDeAtraso").GetInt32(), atrasada.GetProperty("multa").GetDecimal()));
        Assert.Contains("tem filme atrasado", await Recusa("locacoes", new { filmeId = 1, clienteId = 4, atendenteId = 1 }));
        Assert.Equal(1, (await Ler("painel")).GetProperty("atrasadas").GetInt32());

        var r = await Admin.PostAsync($"/api/locacoes/{atrasada.GetProperty("id").GetInt32()}/devolucao", null);
        Assert.Contains("20", await r.Content.ReadAsStringAsync());
        await Criar("locacoes", new { filmeId = 1, clienteId = 4, atendenteId = 1 }); // pagou, pode alugar de novo
    }
}
