using Locadora.Models;
using Locadora.Repositories;
using Locadora.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Locadora.Controllers;

// Tem CPF e salário: aqui até para ler é preciso entrar.
[ApiController, Route("api/atendentes"), Authorize]
public class AtendentesController(AtendenteRepository atendentes) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar() => Ok(await atendentes.ListarAsync());

    [HttpPost]
    public async Task<IActionResult> Criar(AtendentePedido pedido)
    {
        var id = await atendentes.CriarAsync(pedido);
        return Created($"/api/atendentes/{id}", new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Alterar(int id, AtendentePedido pedido) =>
        await atendentes.AlterarAsync(id, pedido) ? NoContent() : throw RegraException.NaoEncontrado("Atendente");

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Apagar(int id) =>
        await atendentes.ApagarAsync(id) ? NoContent() : throw RegraException.NaoEncontrado("Atendente");
}
