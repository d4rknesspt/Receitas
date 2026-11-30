namespace Receitas.Models;

public static class CalculoClassificacao
{
    public static int? MediaArredondada(IReadOnlyCollection<int> valores)
    {
        if (valores.Count == 0)
        {
            return null;
        }

        var media = (decimal)valores.Sum() / valores.Count;

        return (int)Math.Ceiling(media - 0.5m);
    }
}