using Locadora.Models;
using Locadora.Repositories;
using Locadora.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Locadora.Controllers;

// CPF e endereço são dados pessoais: aqui até para ler é preciso entrar.
[ApiController, Route("api/clientes"), Authorize]
public class ClientesController(ClienteRepository clientes) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar() => Ok(await clientes.ListarAsync());

    [HttpPost]
    public async Task<IActionResult> Criar(ClientePedido pedido)
    {
        var id = await clientes.CriarAsync(pedido);
        return Created($"/api/clientes/{id}", new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Alterar(int id, ClientePedido pedido) =>
        await clientes.AlterarAsync(id, pedido) ? NoContent() : throw RegraException.NaoEncontrado("Cliente");

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Apagar(int id) =>
        await clientes.ApagarAsync(id) ? NoContent() : throw RegraException.NaoEncontrado("Cliente");
}
