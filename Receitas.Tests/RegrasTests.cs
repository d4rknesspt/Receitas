using Receitas.Models;

namespace Receitas.Tests;

public class CalculoClassificacaoTests
{
    [Fact]
    public void SemVotos_DevolveNulo()
    {
        Assert.Null(CalculoClassificacao.MediaArredondada(Array.Empty<int>()));
    }

    [Theory]
    [InlineData(new[] { 4 }, 4)]
    [InlineData(new[] { 3, 4 }, 3)]
    [InlineData(new[] { 4, 5 }, 4)]
    [InlineData(new[] { 1, 2 }, 1)]
    [InlineData(new[] { 3, 4, 4 }, 4)]
    [InlineData(new[] { 2, 3, 3 }, 3)]
    [InlineData(new[] { 1, 1, 2 }, 1)]
    [InlineData(new[] { 5, 5, 5 }, 5)]
    public void MediaArredondada_SegueARegraDoEnunciado(int[] votos, int esperado)
    {
        Assert.Equal((int?)esperado, CalculoClassificacao.MediaArredondada(votos));
    }
}

public class MedidasTests
{
    [Theory]
    [InlineData(TipoMedida.Unidade, "unidade", true)]
    [InlineData(TipoMedida.Unidade, "g", false)]
    [InlineData(TipoMedida.Peso, "g", true)]
    [InlineData(TipoMedida.Peso, "kg", true)]
    [InlineData(TipoMedida.Peso, "ml", false)]
    [InlineData(TipoMedida.Peso, "colher de sopa", false)]
    [InlineData(TipoMedida.Volume, "ml", true)]
    [InlineData(TipoMedida.Volume, "l", true)]
    [InlineData(TipoMedida.Volume, "g", false)]
    public void UnidadeValida_DependeDoTipoDoIngrediente(TipoMedida tipo, string unidade, bool esperado)
    {
        Assert.Equal(esperado, Medidas.UnidadeValida(tipo, unidade));
    }

    [Theory]
    [InlineData(TipoMedida.Unidade, 2, true)]
    [InlineData(TipoMedida.Unidade, 2.5, false)]
    [InlineData(TipoMedida.Unidade, 0, false)]
    [InlineData(TipoMedida.Peso, 0.5, true)]
    [InlineData(TipoMedida.Peso, 0.25, true)]
    [InlineData(TipoMedida.Peso, 0.555, false)]
    [InlineData(TipoMedida.Peso, -1, false)]
    [InlineData(TipoMedida.Volume, 1.5, true)]
    public void QuantidadeValida_UnidadesSoInteiras(TipoMedida tipo, double quantidade, bool esperado)
    {
        Assert.Equal(esperado, Medidas.QuantidadeValida(tipo, (decimal)quantidade));
    }
}