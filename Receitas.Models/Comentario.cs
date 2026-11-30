namespace Receitas.Models;

public class Comentario
{
    public int Id { get; set; }

    public int ReceitaId { get; set; }
    public Receita Receita { get; set; } = null!;

    public int UtilizadorId { get; set; }
    public Utilizador Utilizador { get; set; } = null!;

    public string Texto { get; set; } = string.Empty;
    public DateTime Data { get; set; }
}