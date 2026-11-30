using Microsoft.EntityFrameworkCore;
using Receitas.Models;

namespace Receitas.DAL.Repositories;

public class ComentarioRepository : IComentarioRepository
{
    private readonly ReceitasDbContext _db;

    public ComentarioRepository(ReceitasDbContext db)
    {
        _db = db;
    }

    public async Task<List<Comentario>> ObterDaReceitaAsync(int receitaId)
    {
        return await _db.Comentarios
            .Include(c => c.Utilizador)
            .Where(c => c.ReceitaId == receitaId)
            .OrderByDescending(c => c.Data)
            .ToListAsync();
    }

    public async Task<Comentario?> ObterPorIdAsync(int id)
    {
        return await _db.Comentarios
            .Include(c => c.Utilizador)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Comentario> CriarAsync(Comentario comentario)
    {
        _db.Comentarios.Add(comentario);
        await _db.SaveChangesAsync();
        return comentario;
    }

    public async Task ApagarAsync(Comentario comentario)
    {
        _db.Comentarios.Remove(comentario);
        await _db.SaveChangesAsync();
    }
}