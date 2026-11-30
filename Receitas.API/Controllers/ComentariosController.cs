using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Receitas.Models.Dtos;
using Receitas.Services;

namespace Receitas.API.Controllers;

[ApiController]
[Route("api")]
public class ComentariosController : ControllerBase
{
    private readonly IComentarioService _servico;

    public ComentariosController(IComentarioService servico)
    {
        _servico = servico;
    }

    private int UtilizadorId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private bool EAdmin => User.IsInRole("Administrador");

    private int? UtilizadorIdOpcional =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? (int?)id : null;

    [HttpGet("receitas/{receitaId}/comentarios")]
    public async Task<ActionResult<List<ComentarioDto>>> Obter(int receitaId)
    {
        var lista = await _servico.ObterDaReceitaAsync(receitaId, UtilizadorIdOpcional, EAdmin);
        return lista == null ? NotFound() : Ok(lista);
    }

    [Authorize]
    [HttpPost("receitas/{receitaId}/comentarios")]
    public async Task<ActionResult<ComentarioDto>> Criar(int receitaId, ComentarioCriarDto dto)
    {
        try
        {
            var criado = await _servico.CriarAsync(receitaId, dto.Texto, UtilizadorId);
            return criado == null
                ? NotFound()
                : Created($"/api/receitas/{receitaId}/comentarios", criado);
        }
        catch (RegraNegocioException e)
        {
            return BadRequest(new { mensagem = e.Message });
        }
    }

    [Authorize]
    [HttpDelete("comentarios/{id}")]
    public async Task<IActionResult> Apagar(int id)
    {
        var resultado = await _servico.ApagarAsync(id, UtilizadorId, EAdmin);

        return resultado switch
        {
            ResultadoOperacao.Sucesso => NoContent(),
            ResultadoOperacao.SemPermissao => Forbid(),
            _ => NotFound()
        };
    }
}