using Microsoft.EntityFrameworkCore;
using Receitas.DAL.Repositories;
using Receitas.Models;

namespace Receitas.Tests;

public class UtilizadorRepositoryTests : IDisposable
{
    private readonly BaseDadosTeste _bd = new();
    private readonly UtilizadorRepository _repositorio;

    public UtilizadorRepositoryTests()
    {
        _repositorio = new UtilizadorRepository(_bd.Db);
    }

    public void Dispose() => _bd.Dispose();

    [Fact]
    public async Task CriarAsync_EmailRepetido_ViolaOIndiceUnico()
    {
        await _repositorio.CriarAsync(
            new Utilizador { Nome = "Ana", Email = "ana@teste.pt", PasswordHash = "x" });

        var duplicado = new Utilizador { Nome = "Outra Ana", Email = "ana@teste.pt", PasswordHash = "x" };

        await Assert.ThrowsAsync<DbUpdateException>(() => _repositorio.CriarAsync(duplicado));
    }

    [Fact]
    public async Task ObterPorEmailAsync_DevolveOUtilizadorCerto()
    {
        var ana = Dados.NovoUtilizador(_bd.Db, "Ana");
        Dados.NovoUtilizador(_bd.Db, "Rui");

        var obtido = await _repositorio.ObterPorEmailAsync("ana@teste.pt");

        Assert.NotNull(obtido);
        Assert.Equal(ana.Id, obtido.Id);
        Assert.Null(await _repositorio.ObterPorEmailAsync("ninguem@teste.pt"));
    }

    [Fact]
    public async Task EmailExisteAsync_PodeIgnorarOProprioUtilizador()
    {
        var ana = Dados.NovoUtilizador(_bd.Db, "Ana");

        Assert.True(await _repositorio.EmailExisteAsync("ana@teste.pt"));
        Assert.False(await _repositorio.EmailExisteAsync("ana@teste.pt", ana.Id));
        Assert.False(await _repositorio.EmailExisteAsync("outro@teste.pt"));
    }

    [Fact]
    public async Task DefinirBloqueioAsync_BloqueiaEDesbloqueia()
    {
        var ana = Dados.NovoUtilizador(_bd.Db, "Ana");

        Assert.True(await _repositorio.DefinirBloqueioAsync(ana.Id, true));
        _bd.Db.ChangeTracker.Clear();
        Assert.True((await _repositorio.ObterPorIdAsync(ana.Id))!.Bloqueado);

        Assert.True(await _repositorio.DefinirBloqueioAsync(ana.Id, false));
        _bd.Db.ChangeTracker.Clear();
        Assert.False((await _repositorio.ObterPorIdAsync(ana.Id))!.Bloqueado);
    }

    [Fact]
    public async Task DefinirBloqueioAsync_UtilizadorInexistente_DevolveFalso()
    {
        Assert.False(await _repositorio.DefinirBloqueioAsync(999, true));
    }
}