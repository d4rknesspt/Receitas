using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Receitas.Models.Dtos;
using Receitas.Services;

namespace Receitas.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class PerfilController : ControllerBase
{
    private readonly IAuthService _auth;

    public PerfilController(IAuthService auth)
    {
        _auth = auth;
    }

    private int UtilizadorId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<PerfilDto>> Obter()
    {
        var perfil = await _auth.ObterPerfilAsync(UtilizadorId);
        return perfil == null ? NotFound() : Ok(perfil);
    }

    [HttpPut]
    public async Task<ActionResult<AuthRespostaDto>> Atualizar(PerfilAtualizarDto dto)
    {
        try
        {
            var resposta = await _auth.AtualizarPerfilAsync(UtilizadorId, dto);
            return resposta == null ? NotFound() : Ok(resposta);
        }
        catch (RegraNegocioException e)
        {
            return Conflict(new { mensagem = e.Message });
        }
    }

    [HttpPut("password")]
    public async Task<IActionResult> AlterarPassword(AlterarPasswordDto dto)
    {
        try
        {
            await _auth.AlterarPasswordAsync(UtilizadorId, dto);
            return NoContent();
        }
        catch (RegraNegocioException e)
        {
            return BadRequest(new { mensagem = e.Message });
        }
    }
}