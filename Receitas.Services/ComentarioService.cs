using Receitas.DAL.Repositories;
using Receitas.Models;
using Receitas.Models.Dtos;

namespace Receitas.Services;

public class ComentarioService : IComentarioService
{
    private readonly IComentarioRepository _comentarios;
    private readonly IReceitaRepository _receitas;

    public ComentarioService(IComentarioRepository comentarios, IReceitaRepository receitas)
    {
        _comentarios = comentarios;
        _receitas = receitas;
    }

    public async Task<List<ComentarioDto>?> ObterDaReceitaAsync(int receitaId, int? utilizadorId, bool eAdmin)
    {
        var receita = await _receitas.ObterPorIdAsync(receitaId);

        if (receita == null)
        {
            return null;
        }

        var visivel = receita.Validada
            || eAdmin
            || (utilizadorId.HasValue && receita.AutorId == utilizadorId.Value);

        if (!visivel)
        {
            return null;
        }

        var comentarios = await _comentarios.ObterDaReceitaAsync(receitaId);
        return comentarios.Select(ParaDto).ToList();
    }

    public async Task<ComentarioDto?> CriarAsync(int receitaId, string texto, int utilizadorId)
    {
        var receita = await _receitas.ObterPorIdAsync(receitaId);

        if (receita == null)
        {
            return null;
        }

        if (!receita.Validada)
        {
            throw new RegraNegocioException("Só é possível comentar receitas validadas.");
        }

        var criado = await _comentarios.CriarAsync(new Comentario
        {
            ReceitaId = receitaId,
            UtilizadorId = utilizadorId,
            Texto = texto.Trim(),
            Data = DateTime.UtcNow
        });

        var completo = await _comentarios.ObterPorIdAsync(criado.Id);
        return ParaDto(completo!);
    }

    public async Task<ResultadoOperacao> ApagarAsync(int id, int utilizadorId, bool eAdmin)
    {
        var comentario = await _comentarios.ObterPorIdAsync(id);

        if (comentario == null)
        {
            return ResultadoOperacao.NaoEncontrada;
        }

        if (!eAdmin && comentario.UtilizadorId != utilizadorId)
        {
            return ResultadoOperacao.SemPermissao;
        }

        await _comentarios.ApagarAsync(comentario);
        return ResultadoOperacao.Sucesso;
    }

    private static ComentarioDto ParaDto(Comentario c)
    {
        return new ComentarioDto
        {
            Id = c.Id,
            Texto = c.Texto,
            Data = c.Data,
            AutorId = c.UtilizadorId,
            Autor = c.Utilizador?.Nome ?? string.Empty
        };
    }
}