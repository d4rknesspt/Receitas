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
    }
}