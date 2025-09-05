using Microsoft.EntityFrameworkCore;
using MongoDB.EntityFrameworkCore.Extensions;
using Hypesoft.Domain.Entities;

namespace Hypesoft.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        // Collections
        mb.Entity<Product>().ToCollection("products");
        mb.Entity<Category>().ToCollection("categories");

        // Keys & Indexes
        mb.Entity<Product>().HasKey(x => x.Id);
        mb.Entity<Category>().HasKey(x => x.Id);

        // Indexes (Indices de leitura)
        mb.Entity<Product>().HasIndex(x => x.Name);
        mb.Entity<Product>().HasIndex(x => x.CategoryId);

        // ÚNICO em Category.Name (não permite nomes duplicados)
        mb.Entity<Category>()
            .HasIndex(c => c.Name)
            .IsUnique();
    }
}
