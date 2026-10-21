using Microsoft.EntityFrameworkCore;
using NordRig.Models;

namespace NordRig.Data;

// The connection between our C# classes and the database
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
  // Becomes the Products table
  public DbSet<Product> Products => Set<Product>();

  // Becomes the Categories table
  public DbSet<Category> Categories => Set<Category>();

  // Becomes the Carts table
  public DbSet<Cart> Carts => Set<Cart>();

  // Becomes the CartItems table
  public DbSet<CartItem> CartItems => Set<CartItem>();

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

    // Two categories can never share the same UrlSlug
    modelBuilder.Entity<Category>()
      .HasIndex(category => category.UrlSlug)
      .IsUnique();

    // A product can only be in a cart once, a second add increases the quantity of the same row
    modelBuilder.Entity<CartItem>()
      .HasIndex(cartItem => new { cartItem.CartId, cartItem.ProductId })
      .IsUnique();
  }
}

