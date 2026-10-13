using Microsoft.EntityFrameworkCore;
using NordRig.Models;

namespace NordRig.Data;

// The connection between our C# classes and the database
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
  // Becomes the Products table
  public DbSet<Product> Products => Set<Product>();

  // Rules that cannot be written as attributes on the model.
  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    // Store prices with 2 decimals, e.g. 1299.99
    modelBuilder.Entity<Product>()
      .Property(product => product.Price)
      .HasPrecision(18, 2);

    // Two prodcuts can never share the same UrlSlug
    modelBuilder.Entity<Product>()
      .HasIndex(product => product.UrlSlug)
      .IsUnique();
  }
}

