using Receitas.Models;

namespace Receitas.DAL.Repositories;

public interface IReceitaRepository
{
    Task<List<Receita>> ObterTodasAsync();
    Task<Receita?> ObterPorIdAsync(int id);
    Task<Receita> CriarAsync(Receita receita);
    Task<bool> AtualizarAsync(Receita receita);
    Task<bool> DefinirValidacaoAsync(int id, bool validada);
    Task<bool> ApagarAsync(int id);
    Task GuardarClassificacaoAsync(int receitaId, int utilizadorId, int valor);
    Task DefinirFavoritoAsync(int receitaId, int utilizadorId, bool favorito);
}