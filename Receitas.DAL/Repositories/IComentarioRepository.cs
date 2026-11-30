using Receitas.Models;

namespace Receitas.DAL.Repositories;

public interface IComentarioRepository
{
    Task<List<Comentario>> ObterDaReceitaAsync(int receitaId);
    Task<Comentario?> ObterPorIdAsync(int id);
    Task<Comentario> CriarAsync(Comentario comentario);
    Task ApagarAsync(Comentario comentario);
}