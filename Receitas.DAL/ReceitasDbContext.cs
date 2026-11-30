using Microsoft.EntityFrameworkCore;
using Receitas.Models;

namespace Receitas.DAL;

public class ReceitasDbContext : DbContext
{
    public ReceitasDbContext(DbContextOptions<ReceitasDbContext> options)
        : base(options)
    {
    }

    public DbSet<Receita> Receitas => Set<Receita>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Ingrediente> Ingredientes => Set<Ingrediente>();
    public DbSet<ReceitaIngrediente> ReceitaIngredientes => Set<ReceitaIngrediente>();
    public DbSet<Utilizador> Utilizadores => Set<Utilizador>();
    public DbSet<Classificacao> Classificacoes => Set<Classificacao>();
    public DbSet<Comentario> Comentarios => Set<Comentario>();
    public DbSet<Favorito> Favoritos => Set<Favorito>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ReceitaIngrediente>()
            .Property(ri => ri.Quantidade)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Utilizador>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Classificacao>()
            .HasOne(c => c.Utilizador)
            .WithMany()
            .HasForeignKey(c => c.UtilizadorId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Classificacao>()
            .HasIndex(c => new { c.ReceitaId, c.UtilizadorId })
            .IsUnique();

        modelBuilder.Entity<Comentario>()
            .HasOne(c => c.Utilizador)
            .WithMany()
            .HasForeignKey(c => c.UtilizadorId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Favorito>()
            .HasOne(f => f.Utilizador)
            .WithMany()
            .HasForeignKey(f => f.UtilizadorId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Favorito>()
            .HasIndex(f => new { f.ReceitaId, f.UtilizadorId })
            .IsUnique();
    }
}