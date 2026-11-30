using Receitas.DAL;
using Receitas.Models;
using Receitas.Models.Dtos;

namespace Receitas.Tests;

public static class Dados
{
    public static Utilizador NovoUtilizador(
        ReceitasDbContext db, string nome, Perfil perfil = Perfil.Utilizador)
    {
        var utilizador = new Utilizador
        {
            Nome = nome,
            Email = $"{nome.ToLowerInvariant()}@teste.pt",
            PasswordHash = "hash",
            Perfil = perfil
        };

        db.Utilizadores.Add(utilizador);
        db.SaveChanges();
        return utilizador;
    }

    public static Categoria NovaCategoria(ReceitasDbContext db, string nome = "Sobremesa")
    {
        var categoria = new Categoria { Nome = nome };

        db.Categorias.Add(categoria);
        db.SaveChanges();
        return categoria;
    }

    public static Ingrediente NovoIngrediente(
        ReceitasDbContext db, string nome, TipoMedida tipo, bool validado = true)
    {
        var ingrediente = new Ingrediente { Nome = nome, TipoMedida = tipo, Validado = validado };

        db.Ingredientes.Add(ingrediente);
        db.SaveChanges();
        return ingrediente;
    }

    public static Receita NovaReceita(
        ReceitasDbContext db,
        Utilizador autor,
        Categoria categoria,
        bool validada = true,
        string titulo = "Receita de teste")
    {
        var receita = new Receita
        {
            Titulo = titulo,
            ModoPreparacao = "Preparação de teste com texto suficiente.",
            CategoriaId = categoria.Id,
            Dificuldade = Dificuldade.Facil,
            DuracaoMinutos = 30,
            Validada = validada,
            AutorId = autor.Id
        };

        db.Receitas.Add(receita);
        db.SaveChanges();
        return receita;
    }

    public static ReceitaGuardarDto NovoDto(
        int categoriaId,
        params (int ingredienteId, decimal quantidade, string unidade)[] linhas)
    {
        return new ReceitaGuardarDto
        {
            Titulo = "Bolo de teste",
            ModoPreparacao = "Misture tudo e leve ao forno.",
            CategoriaId = categoriaId,
            Dificuldade = Dificuldade.Facil,
            DuracaoMinutos = 30,
            Ingredientes = linhas
                .Select(l => new ReceitaIngredienteGuardarDto
                {
                    IngredienteId = l.ingredienteId,
                    Quantidade = l.quantidade,
                    Unidade = l.unidade
                })
                .ToList()
        };
    }
}