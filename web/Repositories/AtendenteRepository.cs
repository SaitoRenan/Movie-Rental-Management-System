using Dapper;
using Locadora.Banco;
using Locadora.Models;

namespace Locadora.Repositories;

public class AtendenteRepository(BancoDeDados banco)
{
    public async Task<IEnumerable<Atendente>> ListarAsync()
    {
        await using var con = await banco.AbrirAsync();
        return await con.QueryAsync<Atendente>("SELECT * FROM atendentes ORDER BY nome");
    }

    public async Task<int> CriarAsync(AtendentePedido p)
    {
        await using var con = await banco.AbrirAsync();
        return await con.ExecuteScalarAsync<int>("""
            INSERT INTO atendentes (nome, cpf, telefone, salario) VALUES (@Nome, @Cpf, @Telefone, @Salario);
            SELECT LAST_INSERT_ID();
            """, p with { Cpf = CpfAttribute.SoNumeros(p.Cpf) });
    }

    public async Task<bool> AlterarAsync(int id, AtendentePedido p)
    {
        await using var con = await banco.AbrirAsync();
        var dados = new DynamicParameters(p with { Cpf = CpfAttribute.SoNumeros(p.Cpf) });
        dados.Add("id", id);
        return await con.ExecuteAsync("UPDATE atendentes SET nome = @Nome, cpf = @Cpf, telefone = @Telefone, salario = @Salario WHERE id = @id", dados) > 0;
    }

    public async Task<bool> ApagarAsync(int id)
    {
        await using var con = await banco.AbrirAsync();
        return await con.ExecuteAsync("DELETE FROM atendentes WHERE id = @id", new { id }) > 0;
    }
}
