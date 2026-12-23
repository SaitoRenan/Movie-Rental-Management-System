using Locadora.Models;
using Locadora.Repositories;
using Locadora.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Locadora.Controllers;

[ApiController, Route("api"), Authorize]
public class LocacoesController(LocacaoRepository locacoes, LocacaoService servico) : ControllerBase
{
    private static DateOnly Hoje => DateOnly.FromDateTime(DateTime.Today);

    [HttpGet("locacoes")]
    public async Task<IActionResult> Listar(bool abertas = true)
    {
        var lista = (await locacoes.ListarAsync(abertas)).ToList();
        // Enquanto o filme está na rua, a multa cresce a cada dia. Aqui ela é calculada até hoje.
        foreach (var l in lista)
        {
            l.DiasDeAtraso = LocacaoService.DiasDeAtraso(l.Prevista, l.DevolvidaEm ?? Hoje);
            if (l.DevolvidaEm is null) l.Multa = LocacaoService.Multa(l.Prevista, Hoje);
        }
        return Ok(lista);
    }

    [HttpPost("locacoes")]
    public async Task<IActionResult> Alugar(LocacaoPedido pedido)
    {
        var id = await servico.AlugarAsync(pedido, Hoje);
        return Created($"/api/locacoes/{id}", new { id });
    }

    [HttpPost("locacoes/{id:int}/devolucao")]
    public async Task<IActionResult> Devolver(int id) => Ok(new { multa = await servico.DevolverAsync(id, Hoje) });

    [HttpGet("painel")]
    public async Task<IActionResult> Painel() => Ok(await locacoes.PainelAsync());
}
