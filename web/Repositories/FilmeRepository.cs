using Dapper;
using Locadora.Banco;
using Locadora.Models;

namespace Locadora.Repositories;

public class FilmeRepository(BancoDeDados banco)
{
    public async Task<IEnumerable<Filme>> ListarAsync()
    {
        await using var con = await banco.AbrirAsync();
        // COUNT(l.id) conta só as locações em aberto, porque o LEFT JOIN já filtrou por devolvida_em vazio.
        return await con.QueryAsync<Filme>("""
            SELECT f.id, f.titulo, f.genero, f.ano, f.diretor, f.duracao_min, f.classificacao, f.copias, f.copias - COUNT(l.id) AS disponiveis
            FROM filmes f
            LEFT JOIN locacoes l ON l.filme_id = f.id AND l.devolvida_em IS NULL
            GROUP BY f.id, f.titulo, f.genero, f.ano, f.diretor, f.duracao_min, f.classificacao, f.copias
            ORDER BY f.genero, f.titulo
            """);
    }

    public async Task<int> CriarAsync(FilmePedido p)
    {
        await using var con = await banco.AbrirAsync();
        return await con.ExecuteScalarAsync<int>("""
            INSERT INTO filmes (titulo, genero, ano, diretor, duracao_min, classificacao, copias) VALUES (@Titulo, @Genero, @Ano, @Diretor, @DuracaoMin, @Classificacao, @Copias);
            SELECT LAST_INSERT_ID();
            """, p);
    }

    public async Task<bool> ApagarAsync(int id)
    {
        await using var con = await banco.AbrirAsync();
        return await con.ExecuteAsync("DELETE FROM filmes WHERE id = @id", new { id }) > 0;
    }
}
