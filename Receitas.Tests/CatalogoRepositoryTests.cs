using Receitas.DAL.Repositories;
using Receitas.Models;

namespace Receitas.Tests;

public class CatalogoRepositoryTests : IDisposable
{
    private readonly BaseDadosTeste _bd = new();
    private readonly CatalogoRepository _repositorio;

    public CatalogoRepositoryTests()
    {
        _repositorio = new CatalogoRepository(_bd.Db);
    }

    public void Dispose() => _bd.Dispose();

    [Fact]
    public async Task ObterIngredientesValidadosAsync_ExcluiOsPendentes()
    {
        Dados.NovoIngrediente(_bd.Db, "Farinha", TipoMedida.Peso);
        Dados.NovoIngrediente(_bd.Db, "Açafrão", TipoMedida.Peso, validado: false);

        var validados = await _repositorio.ObterIngredientesValidadosAsync();
        var pendentes = await _repositorio.ObterIngredientesPendentesAsync();

        Assert.Equal("Farinha", Assert.Single(validados).Nome);
        Assert.Equal("Açafrão", Assert.Single(pendentes).Nome);
    }

    [Fact]
    public async Task ObterIngredientesValidadosAsync_VemOrdenadosPorNome()
    {
        Dados.NovoIngrediente(_bd.Db, "Sal", TipoMedida.Peso);
        Dados.NovoIngrediente(_bd.Db, "Azeite", TipoMedida.Volume);
        Dados.NovoIngrediente(_bd.Db, "Manteiga", TipoMedida.Peso);

        var nomes = (await _repositorio.ObterIngredientesValidadosAsync()).Select(i => i.Nome).ToList();

        Assert.Equal(new[] { "Azeite", "Manteiga", "Sal" }, nomes);
    }

    [Fact]
    public async Task ValidarIngredienteAsync_PassaOIngredienteAValidado()
    {
        var pendente = Dados.NovoIngrediente(_bd.Db, "Açafrão", TipoMedida.Peso, validado: false);

        var resultado = await _repositorio.ValidarIngredienteAsync(pendente.Id);

        Assert.True(resultado);
        Assert.Empty(await _repositorio.ObterIngredientesPendentesAsync());
        Assert.False(await _repositorio.ValidarIngredienteAsync(999));
    }

    [Fact]
    public async Task IngredienteExisteAsync_PodeIgnorarOProprioIngrediente()
    {
        var sal = Dados.NovoIngrediente(_bd.Db, "Sal", TipoMedida.Peso);

        Assert.True(await _repositorio.IngredienteExisteAsync("Sal"));
        Assert.False(await _repositorio.IngredienteExisteAsync("Sal", sal.Id));
        Assert.False(await _repositorio.IngredienteExisteAsync("Pimenta"));
    }

    [Fact]
    public async Task ApagarIngredienteAsync_RemoveOIngrediente()
    {
        var pendente = Dados.NovoIngrediente(_bd.Db, "Teste", TipoMedida.Peso, validado: false);

        await _repositorio.ApagarIngredienteAsync(pendente);

        Assert.Null(await _repositorio.ObterIngredientePorIdAsync(pendente.Id));
    }

    [Fact]
    public async Task ObterIngredientesPorIdsAsync_DevolveSoOsPedidos()
    {
        var farinha = Dados.NovoIngrediente(_bd.Db, "Farinha", TipoMedida.Peso);
        Dados.NovoIngrediente(_bd.Db, "Sal", TipoMedida.Peso);
        var ovos = Dados.NovoIngrediente(_bd.Db, "Ovos", TipoMedida.Unidade);

        var obtidos = await _repositorio.ObterIngredientesPorIdsAsync(new List<int> { farinha.Id, ovos.Id });

        Assert.Equal(2, obtidos.Count);
    }
}