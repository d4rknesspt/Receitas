namespace Receitas.Models;

public class Favorito
{
    public int Id { get; set; }

    public int ReceitaId { get; set; }
    public Receita Receita { get; set; } = null!;

    public int UtilizadorId { get; set; }
    public Utilizador Utilizador { get; set; } = null!;
}