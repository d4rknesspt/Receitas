using Receitas.DAL.Repositories;
using Receitas.Models;
using Receitas.Services;

namespace Receitas.Tests;

public class ReceitaServiceTests : IDisposable
{
    private readonly BaseDadosTeste _bd = new();
    private readonly ReceitaService _servico;

    public ReceitaServiceTests()
    {
        _servico = new ReceitaService(
            new ReceitaRepository(_bd.Db),
            new CatalogoRepository(_bd.Db));
    }

    public void Dispose() => _bd.Dispose();

    [Fact]
    public async Task Criar_ReceitaNasceNaoValidadaEComOAutorCerto()
    {
        var autor = Dados.NovoUtilizador(_bd.Db, "Ana");
        var categoria = Dados.NovaCategoria(_bd.Db);
        var farinha = Dados.NovoIngrediente(_bd.Db, "Farinha", TipoMedida.Peso);

        var criada = await _servico.CriarAsync(
            Dados.NovoDto(categoria.Id, (farinha.Id, 200m, "g")), autor.Id);

        Assert.False(criada.Validada);
        Assert.Equal(autor.Id, criada.AutorId);
        Assert.Single(criada.Ingredientes);
    }

    [Fact]
    public async Task Criar_UnidadeNaoPermitidaParaOIngrediente_LancaExcecao()
    {
        var autor = Dados.NovoUtilizador(_bd.Db, "Ana");
        var categoria = Dados.NovaCategoria(_bd.Db);
        var ovos = Dados.NovoIngrediente(_bd.Db, "Ovos", TipoMedida.Unidade);

        var dto = Dados.NovoDto(categoria.Id, (ovos.Id, 3m, "g"));

        await Assert.ThrowsAsync<RegraNegocioException>(() => _servico.CriarAsync(dto, autor.Id));
    }

    [Fact]
    public async Task Criar_QuantidadeDecimalEmIngredienteContadoPorUnidade_LancaExcecao()
    {
        var autor = Dados.NovoUtilizador(_bd.Db, "Ana");
        var categoria = Dados.NovaCategoria(_bd.Db);
        var ovos = Dados.NovoIngrediente(_bd.Db, "Ovos", TipoMedida.Unidade);

        var dto = Dados.NovoDto(categoria.Id, (ovos.Id, 2.5m, "unidade"));

        await Assert.ThrowsAsync<RegraNegocioException>(() => _servico.CriarAsync(dto, autor.Id));
    }

    [Fact]
    public async Task Criar_IngredienteRepetido_LancaExcecao()
    {
        var autor = Dados.NovoUtilizador(_bd.Db, "Ana");
        var categoria = Dados.NovaCategoria(_bd.Db);
        var farinha = Dados.NovoIngrediente(_bd.Db, "Farinha", TipoMedida.Peso);

        var dto = Dados.NovoDto(categoria.Id, (farinha.Id, 100m, "g"), (farinha.Id, 50m, "g"));

        await Assert.ThrowsAsync<RegraNegocioException>(() => _servico.CriarAsync(dto, autor.Id));
    }

    [Fact]
    public async Task Criar_IngredienteAindaNaoValidado_LancaExcecao()
    {
        var autor = Dados.NovoUtilizador(_bd.Db, "Ana");
        var categoria = Dados.NovaCategoria(_bd.Db);
        var acafrao = Dados.NovoIngrediente(_bd.Db, "Açafrão", TipoMedida.Peso, validado: false);

        var dto = Dados.NovoDto(categoria.Id, (acafrao.Id, 1m, "g"));

        await Assert.ThrowsAsync<RegraNegocioException>(() => _servico.CriarAsync(dto, autor.Id));
    }

    [Fact]
    public async Task ObterPorId_ReceitaNaoValidada_SoOAutorEOAdminVeem()
    {
        var autor = Dados.NovoUtilizador(_bd.Db, "Ana");
        var outro = Dados.NovoUtilizador(_bd.Db, "Rui");
        var categoria = Dados.NovaCategoria(_bd.Db);
        var receita = Dados.NovaReceita(_bd.Db, autor, categoria, validada: false);

        Assert.Null(await _servico.ObterPorIdAsync(receita.Id, null, false));
        Assert.Null(await _servico.ObterPorIdAsync(receita.Id, outro.Id, false));
        Assert.NotNull(await _servico.ObterPorIdAsync(receita.Id, autor.Id, false));
        Assert.NotNull(await _servico.ObterPorIdAsync(receita.Id, outro.Id, true));
    }

    [Fact]
    public async Task Atualizar_UtilizadorQueNaoEOAutor_SemPermissao()
    {
        var autor = Dados.NovoUtilizador(_bd.Db, "Ana");
        var outro = Dados.NovoUtilizador(_bd.Db, "Rui");
        var categoria = Dados.NovaCategoria(_bd.Db);
        var farinha = Dados.NovoIngrediente(_bd.Db, "Farinha", TipoMedida.Peso);
        var receita = Dados.NovaReceita(_bd.Db, autor, categoria);

        var resultado = await _servico.AtualizarAsync(
            receita.Id, Dados.NovoDto(categoria.Id, (farinha.Id, 100m, "g")), outro.Id, false);

        Assert.Equal(ResultadoOperacao.SemPermissao, resultado);
    }

    [Fact]
    public async Task Atualizar_Administrador_ConsegueEditarReceitasDeOutros()
    {
        var autor = Dados.NovoUtilizador(_bd.Db, "Ana");
        var admin = Dados.NovoUtilizador(_bd.Db, "Chefe", Perfil.Administrador);
        var categoria = Dados.NovaCategoria(_bd.Db);
        var farinha = Dados.NovoIngrediente(_bd.Db, "Farinha", TipoMedida.Peso);
        var receita = Dados.NovaReceita(_bd.Db, autor, categoria);

        var resultado = await _servico.AtualizarAsync(
            receita.Id, Dados.NovoDto(categoria.Id, (farinha.Id, 100m, "g")), admin.Id, true);

        Assert.Equal(ResultadoOperacao.Sucesso, resultado);
    }

    [Fact]
    public async Task Apagar_UtilizadorQueNaoEOAutor_SemPermissao()
    {
        var autor = Dados.NovoUtilizador(_bd.Db, "Ana");
        var outro = Dados.NovoUtilizador(_bd.Db, "Rui");
        var categoria = Dados.NovaCategoria(_bd.Db);
        var receita = Dados.NovaReceita(_bd.Db, autor, categoria);

        var resultado = await _servico.ApagarAsync(receita.Id, outro.Id, false);

        Assert.Equal(ResultadoOperacao.SemPermissao, resultado);
    }

    [Fact]
    public async Task Classificar_ReceitaInexistente_DevolveNulo()
    {
        Assert.Null(await _servico.ClassificarAsync(999, 4, 1));
    }

    [Fact]
    public async Task Classificar_ReceitaNaoValidada_LancaExcecao()
    {
        var autor = Dados.NovoUtilizador(_bd.Db, "Ana");
        var outro = Dados.NovoUtilizador(_bd.Db, "Rui");
        var categoria = Dados.NovaCategoria(_bd.Db);
        var receita = Dados.NovaReceita(_bd.Db, autor, categoria, validada: false);

        await Assert.ThrowsAsync<RegraNegocioException>(
            () => _servico.ClassificarAsync(receita.Id, 4, outro.Id));
    }

    [Fact]
    public async Task Classificar_ARecitaPropria_LancaExcecao()
    {
        var autor = Dados.NovoUtilizador(_bd.Db, "Ana");
        var categoria = Dados.NovaCategoria(_bd.Db);
        var receita = Dados.NovaReceita(_bd.Db, autor, categoria);

        await Assert.ThrowsAsync<RegraNegocioException>(
            () => _servico.ClassificarAsync(receita.Id, 5, autor.Id));
    }

    [Fact]
    public async Task Classificar_MudarOVoto_NaoAumentaOTotalDeVotos()
    {
        var autor = Dados.NovoUtilizador(_bd.Db, "Ana");
        var votante = Dados.NovoUtilizador(_bd.Db, "Rui");
        var categoria = Dados.NovaCategoria(_bd.Db);
        var receita = Dados.NovaReceita(_bd.Db, autor, categoria);

        await _servico.ClassificarAsync(receita.Id, 2, votante.Id);
        var resumo = await _servico.ClassificarAsync(receita.Id, 5, votante.Id);

        Assert.NotNull(resumo);
        Assert.Equal(1, resumo.TotalVotos);
        Assert.Equal(5, resumo.ClassificacaoMedia);
        Assert.Equal(5, resumo.MinhaClassificacao);
    }

    [Fact]
    public async Task Classificar_MediaDe3Virgula5_ArredondaPara3()
    {
        var autor = Dados.NovoUtilizador(_bd.Db, "Ana");
        var rui = Dados.NovoUtilizador(_bd.Db, "Rui");
        var eva = Dados.NovoUtilizador(_bd.Db, "Eva");
        var categoria = Dados.NovaCategoria(_bd.Db);
        var receita = Dados.NovaReceita(_bd.Db, autor, categoria);

        await _servico.ClassificarAsync(receita.Id, 2, rui.Id);
        var resumo = await _servico.ClassificarAsync(receita.Id, 5, eva.Id);

        Assert.NotNull(resumo);
        Assert.Equal(2, resumo.TotalVotos);
        Assert.Equal(3, resumo.ClassificacaoMedia);
    }

    [Fact]
    public async Task DefinirFavorita_ReceitaNaoValidada_LancaExcecao()
    {
        var autor = Dados.NovoUtilizador(_bd.Db, "Ana");
        var categoria = Dados.NovaCategoria(_bd.Db);
        var receita = Dados.NovaReceita(_bd.Db, autor, categoria, validada: false);

        await Assert.ThrowsAsync<RegraNegocioException>(
            () => _servico.DefinirFavoritaAsync(receita.Id, autor.Id, true));
    }

    [Fact]
    public async Task ObterFavoritas_DevolveSoAsDoUtilizador()
    {
        var autor = Dados.NovoUtilizador(_bd.Db, "Ana");
        var rui = Dados.NovoUtilizador(_bd.Db, "Rui");
        var categoria = Dados.NovaCategoria(_bd.Db);
        var primeira = Dados.NovaReceita(_bd.Db, autor, categoria, titulo: "Primeira");
        var segunda = Dados.NovaReceita(_bd.Db, autor, categoria, titulo: "Segunda");

        await _servico.DefinirFavoritaAsync(primeira.Id, rui.Id, true);
        await _servico.DefinirFavoritaAsync(segunda.Id, autor.Id, true);

        var favoritasDoRui = await _servico.ObterFavoritasAsync(rui.Id);

        var unica = Assert.Single(favoritasDoRui);
        Assert.Equal("Primeira", unica.Titulo);
        Assert.True(unica.EFavorita);
    }
}