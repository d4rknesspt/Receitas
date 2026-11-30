using Microsoft.EntityFrameworkCore;
using Receitas.DAL.Repositories;
using Receitas.Models;

namespace Receitas.Tests;

public class ReceitaRepositoryTests : IDisposable
{
    private readonly BaseDadosTeste _bd = new();
    private readonly ReceitaRepository _repositorio;

    public ReceitaRepositoryTests()
    {
        _repositorio = new ReceitaRepository(_bd.Db);
    }

    public void Dispose() => _bd.Dispose();

    [Fact]
    public async Task CriarAsync_GuardaAReceitaComOsSeusIngredientes()
    {
        var autor = Dados.NovoUtilizador(_bd.Db, "Ana");
        var categoria = Dados.NovaCategoria(_bd.Db);
        var farinha = Dados.NovoIngrediente(_bd.Db, "Farinha", TipoMedida.Peso);

        var receita = new Receita
        {
            Titulo = "Bolo",
            ModoPreparacao = "Misture tudo e leve ao forno.",
            CategoriaId = categoria.Id,
            Dificuldade = Dificuldade.Facil,
            DuracaoMinutos = 40,
            AutorId = autor.Id,
            Ingredientes = new List<ReceitaIngrediente>
            {
                new() { IngredienteId = farinha.Id, Quantidade = 200, Unidade = "g" }
            }
        };

        var criada = await _repositorio.CriarAsync(receita);

        _bd.Db.ChangeTracker.Clear();
        var obtida = await _repositorio.ObterPorIdAsync(criada.Id);

        Assert.NotNull(obtida);
        Assert.Equal("Bolo", obtida.Titulo);
        Assert.Equal("Sobremesa", obtida.Categoria.Nome);
        Assert.Equal("Ana", obtida.Autor.Nome);
        var linha = Assert.Single(obtida.Ingredientes);
        Assert.Equal("Farinha", linha.Ingrediente.Nome);
    }

    [Fact]
    public async Task ObterPorIdAsync_ReceitaInexistente_DevolveNulo()
    {
        Assert.Null(await _repositorio.ObterPorIdAsync(999));
    }

    [Fact]
    public async Task ObterTodasAsync_DevolveTodasAsReceitas()
    {
        var autor = Dados.NovoUtilizador(_bd.Db, "Ana");
        var categoria = Dados.NovaCategoria(_bd.Db);
        Dados.NovaReceita(_bd.Db, autor, categoria, titulo: "Primeira");
        Dados.NovaReceita(_bd.Db, autor, categoria, titulo: "Segunda");

        var todas = await _repositorio.ObterTodasAsync();

        Assert.Equal(2, todas.Count);
    }

    [Fact]
    public async Task AtualizarAsync_SubstituiOsCamposEOsIngredientes()
    {
        var autor = Dados.NovoUtilizador(_bd.Db, "Ana");
        var categoria = Dados.NovaCategoria(_bd.Db);
        var farinha = Dados.NovoIngrediente(_bd.Db, "Farinha", TipoMedida.Peso);
        var ovos = Dados.NovoIngrediente(_bd.Db, "Ovos", TipoMedida.Unidade);
        var receita = Dados.NovaReceita(_bd.Db, autor, categoria);

        _bd.Db.ReceitaIngredientes.Add(new ReceitaIngrediente
        {
            ReceitaId = receita.Id,
            IngredienteId = farinha.Id,
            Quantidade = 100,
            Unidade = "g"
        });
        _bd.Db.SaveChanges();

        var alterada = new Receita
        {
            Id = receita.Id,
            Titulo = "Novo título",
            ModoPreparacao = "Nova preparação com texto suficiente.",
            CategoriaId = categoria.Id,
            Dificuldade = Dificuldade.Media,
            DuracaoMinutos = 10,
            Validada = true,
            Ingredientes = new List<ReceitaIngrediente>
            {
                new() { IngredienteId = ovos.Id, Quantidade = 2, Unidade = "unidade" }
            }
        };

        var resultado = await _repositorio.AtualizarAsync(alterada);

        _bd.Db.ChangeTracker.Clear();
        var obtida = await _repositorio.ObterPorIdAsync(receita.Id);

        Assert.True(resultado);
        Assert.NotNull(obtida);
        Assert.Equal("Novo título", obtida.Titulo);
        Assert.Equal(Dificuldade.Media, obtida.Dificuldade);
        var linha = Assert.Single(obtida.Ingredientes);
        Assert.Equal("Ovos", linha.Ingrediente.Nome);
    }

    [Fact]
    public async Task DefinirValidacaoAsync_AlteraOEstadoDaReceita()
    {
        var autor = Dados.NovoUtilizador(_bd.Db, "Ana");
        var categoria = Dados.NovaCategoria(_bd.Db);
        var receita = Dados.NovaReceita(_bd.Db, autor, categoria, validada: false);

        var resultado = await _repositorio.DefinirValidacaoAsync(receita.Id, true);

        _bd.Db.ChangeTracker.Clear();
        var obtida = await _repositorio.ObterPorIdAsync(receita.Id);

        Assert.True(resultado);
        Assert.NotNull(obtida);
        Assert.True(obtida.Validada);
        Assert.False(await _repositorio.DefinirValidacaoAsync(999, true));
    }

    [Fact]
    public async Task ApagarAsync_RemoveAReceitaEAsSuasClassificacoes()
    {
        var autor = Dados.NovoUtilizador(_bd.Db, "Ana");
        var votante = Dados.NovoUtilizador(_bd.Db, "Rui");
        var categoria = Dados.NovaCategoria(_bd.Db);
        var receita = Dados.NovaReceita(_bd.Db, autor, categoria);
        await _repositorio.GuardarClassificacaoAsync(receita.Id, votante.Id, 4);

        var apagada = await _repositorio.ApagarAsync(receita.Id);

        Assert.True(apagada);
        Assert.Equal(0, await _bd.Db.Receitas.CountAsync());
        Assert.Equal(0, await _bd.Db.Classificacoes.CountAsync());
        Assert.False(await _repositorio.ApagarAsync(receita.Id));
    }

    [Fact]
    public async Task GuardarClassificacaoAsync_NaoDuplicaOVotoDoMesmoUtilizador()
    {
        var autor = Dados.NovoUtilizador(_bd.Db, "Ana");
        var votante = Dados.NovoUtilizador(_bd.Db, "Rui");
        var categoria = Dados.NovaCategoria(_bd.Db);
        var receita = Dados.NovaReceita(_bd.Db, autor, categoria);

        await _repositorio.GuardarClassificacaoAsync(receita.Id, votante.Id, 2);
        await _repositorio.GuardarClassificacaoAsync(receita.Id, votante.Id, 5);

        var votos = await _bd.Db.Classificacoes.ToListAsync();
        var voto = Assert.Single(votos);
        Assert.Equal(5, voto.Valor);
    }

    [Fact]
    public async Task DefinirFavoritoAsync_AdicionaERemoveSemDuplicar()
    {
        var autor = Dados.NovoUtilizador(_bd.Db, "Ana");
        var utilizador = Dados.NovoUtilizador(_bd.Db, "Rui");
        var categoria = Dados.NovaCategoria(_bd.Db);
        var receita = Dados.NovaReceita(_bd.Db, autor, categoria);

        await _repositorio.DefinirFavoritoAsync(receita.Id, utilizador.Id, true);
        await _repositorio.DefinirFavoritoAsync(receita.Id, utilizador.Id, true);
        Assert.Equal(1, await _bd.Db.Favoritos.CountAsync());

        await _repositorio.DefinirFavoritoAsync(receita.Id, utilizador.Id, false);
        Assert.Equal(0, await _bd.Db.Favoritos.CountAsync());
    }
}