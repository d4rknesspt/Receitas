using Receitas.Models.Dtos;

namespace Receitas.Services;

public interface IComentarioService
{
    Task<List<ComentarioDto>?> ObterDaReceitaAsync(int receitaId, int? utilizadorId, bool eAdmin);
    Task<ComentarioDto?> CriarAsync(int receitaId, string texto, int utilizadorId);
    Task<ResultadoOperacao> ApagarAsync(int id, int utilizadorId, bool eAdmin);
}