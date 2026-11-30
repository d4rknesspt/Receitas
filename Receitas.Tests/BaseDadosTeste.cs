using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Receitas.DAL;

namespace Receitas.Tests;

public sealed class BaseDadosTeste : IDisposable
{
    private readonly SqliteConnection _ligacao;

    public ReceitasDbContext Db { get; }

    public BaseDadosTeste()
    {
        _ligacao = new SqliteConnection("DataSource=:memory:");
        _ligacao.Open();

        var opcoes = new DbContextOptionsBuilder<ReceitasDbContext>()
            .UseSqlite(_ligacao)
            .Options;

        Db = new ReceitasDbContext(opcoes);
        Db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        Db.Dispose();
        _ligacao.Dispose();
    }
}