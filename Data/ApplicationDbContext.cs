using Microsoft.EntityFrameworkCore;
using NordRig.Models;

namespace NordRig.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
  public DbSet<Product> Products => Set<Product>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<Product>()
      .Property(product => product.Price)
      .HasPrecision(18, 2);

    modelBuilder.Entity<Product>()
      .HasIndex(product => product.UrlSlug)
      .IsUnique();
  }
}

