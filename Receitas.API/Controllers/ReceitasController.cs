using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Receitas.Models.Dtos;
using Receitas.Services;

namespace Receitas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReceitasController : ControllerBase
{
    private readonly IReceitaService _servico;

    public ReceitasController(IReceitaService servico)
    {
        _servico = servico;
    }

    private int UtilizadorId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private bool EAdmin => User.IsInRole("Administrador");

    private int? UtilizadorIdOpcional =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? (int?)id : null;

    [HttpGet]
    public async Task<ActionResult<List<ReceitaDto>>> ObterTodas([FromQuery] FiltroReceitasDto filtro)
    {
        return Ok(await _servico.ObterTodasAsync(filtro, UtilizadorIdOpcional, EAdmin));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ReceitaDto>> ObterPorId(int id)
    {
        var receita = await _servico.ObterPorIdAsync(id, UtilizadorIdOpcional, EAdmin);
        return receita == null ? NotFound() : Ok(receita);
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ReceitaDto>> Criar(ReceitaGuardarDto dto)
    {
        try
        {
            var criada = await _servico.CriarAsync(dto, UtilizadorId);
            return CreatedAtAction(nameof(ObterPorId), new { id = criada.Id }, criada);
        }
        catch (RegraNegocioException e)
        {
            return BadRequest(new { mensagem = e.Message });
        }
    }

    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(int id, ReceitaGuardarDto dto)
    {
        try
        {
            var resultado = await _servico.AtualizarAsync(id, dto, UtilizadorId, EAdmin);
            return TraduzirResultado(resultado);
        }
        catch (RegraNegocioException e)
        {
            return BadRequest(new { mensagem = e.Message });
        }
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Apagar(int id)
    {
        var resultado = await _servico.ApagarAsync(id, UtilizadorId, EAdmin);
        return TraduzirResultado(resultado);
    }

    [Authorize(Roles = "Administrador")]
    [HttpPut("{id}/validar")]
    public async Task<IActionResult> Validar(int id)
    {
        var validada = await _servico.ValidarAsync(id);
        return validada ? NoContent() : NotFound();
    }

    [Authorize]
    [HttpPut("{id}/classificacao")]
    public async Task<ActionResult<ClassificacaoResumoDto>> Classificar(int id, ClassificarDto dto)
    {
        try
        {
            var resumo = await _servico.ClassificarAsync(id, dto.Valor, UtilizadorId);
            return resumo == null ? NotFound() : Ok(resumo);
        }
        catch (RegraNegocioException e)
        {
            return BadRequest(new { mensagem = e.Message });
        }
    }

    [Authorize]
    [HttpPut("{id}/favorito")]
    public async Task<IActionResult> MarcarFavorita(int id)
    {
        try
        {
            var encontrada = await _servico.DefinirFavoritaAsync(id, UtilizadorId, true);
            return encontrada ? NoContent() : NotFound();
        }
        catch (RegraNegocioException e)
        {
            return BadRequest(new { mensagem = e.Message });
        }
    }

    [Authorize]
    [HttpDelete("{id}/favorito")]
    public async Task<IActionResult> DesmarcarFavorita(int id)
    {
        var encontrada = await _servico.DefinirFavoritaAsync(id, UtilizadorId, false);
        return encontrada ? NoContent() : NotFound();
    }

    [Authorize]
    [HttpGet("~/api/favoritos")]
    public async Task<ActionResult<List<ReceitaDto>>> ObterFavoritas()
    {
        return Ok(await _servico.ObterFavoritasAsync(UtilizadorId));
    }

    private IActionResult TraduzirResultado(ResultadoOperacao resultado)
    {
        return resultado switch
        {
            ResultadoOperacao.Sucesso => NoContent(),
            ResultadoOperacao.SemPermissao => Forbid(),
            _ => NotFound()
        };
    }
}