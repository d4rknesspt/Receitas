using System.ComponentModel.DataAnnotations;

namespace Receitas.Models.Dtos;

public class ComentarioDto
{
    public int Id { get; set; }
    public string Texto { get; set; } = string.Empty;
    public DateTime Data { get; set; }
    public int AutorId { get; set; }
    public string Autor { get; set; } = string.Empty;
}

public class ComentarioCriarDto
{
    [Required, StringLength(1000, MinimumLength = 2)]
    public string Texto { get; set; } = string.Empty;
}