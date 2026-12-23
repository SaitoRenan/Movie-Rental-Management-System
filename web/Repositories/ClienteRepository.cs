using Dapper;
using Locadora.Banco;
using Locadora.Models;

namespace Locadora.Repositories;

public class ClienteRepository(BancoDeDados banco)
{
    public async Task<IEnumerable<Cliente>> ListarAsync()
    {
        await using var con = await banco.AbrirAsync();
        return await con.QueryAsync<Cliente>("""
            SELECT c.*, (SELECT COUNT(*) FROM locacoes l WHERE l.cliente_id = c.id AND l.devolvida_em IS NULL) AS com_ele
            FROM clientes c ORDER BY c.nome
            """);
    }

    public async Task<int> CriarAsync(ClientePedido p)
    {
        await using var con = await banco.AbrirAsync();
        return await con.ExecuteScalarAsync<int>("""
            INSERT INTO clientes (nome, cpf, nascimento, telefone, endereco) VALUES (@Nome, @Cpf, @Nascimento, @Telefone, @Endereco);
            SELECT LAST_INSERT_ID();
            """, p with { Cpf = CpfAttribute.SoNumeros(p.Cpf) });
    }

    public async Task<bool> AlterarAsync(int id, ClientePedido p)
    {
        await using var con = await banco.AbrirAsync();
        var dados = new DynamicParameters(p with { Cpf = CpfAttribute.SoNumeros(p.Cpf) });
        dados.Add("id", id);
        return await con.ExecuteAsync("UPDATE clientes SET nome = @Nome, cpf = @Cpf, nascimento = @Nascimento, telefone = @Telefone, endereco = @Endereco WHERE id = @id", dados) > 0;
    }

    public async Task<bool> ApagarAsync(int id)
    {
        await using var con = await banco.AbrirAsync();
        return await con.ExecuteAsync("DELETE FROM clientes WHERE id = @id", new { id }) > 0;
    }
}
