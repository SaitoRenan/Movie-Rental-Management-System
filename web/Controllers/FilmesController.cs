using Locadora.Models;
using Locadora.Repositories;
using Locadora.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Locadora.Controllers;

// GET lê, POST cria, PUT altera e DELETE apaga. Ver a prateleira é livre; mudar exige entrar ([Authorize]).
[ApiController, Route("api/filmes")]
public class FilmesController(FilmeRepository filmes, LocacaoService locacoes) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar() => Ok(await filmes.ListarAsync());

    [HttpPost, Authorize]
    public async Task<IActionResult> Criar(FilmePedido pedido)
    {
        var id = await filmes.CriarAsync(pedido);
        return Created($"/api/filmes/{id}", new { id });
    }

    [HttpPut("{id:int}"), Authorize]
    public async Task<IActionResult> Alterar(int id, FilmePedido pedido) =>
        await locacoes.AlterarFilmeAsync(id, pedido) ? NoContent() : throw RegraException.NaoEncontrado("Filme");

    [HttpDelete("{id:int}"), Authorize]
    public async Task<IActionResult> Apagar(int id) =>
        await filmes.ApagarAsync(id) ? NoContent() : throw RegraException.NaoEncontrado("Filme");
}
