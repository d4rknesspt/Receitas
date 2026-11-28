namespace Receitas.Models;

public class Classificacao
{
    public int Id { get; set; }

    public int ReceitaId { get; set; }
    public Receita Receita { get; set; } = null!;

    public int UtilizadorId { get; set; }
    public Utilizador Utilizador { get; set; } = null!;

    public int Valor { get; set; }
}