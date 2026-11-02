using Microsoft.EntityFrameworkCore;
using NordRig.Models;

namespace NordRig.Data;

// Kopplingen mellan våra C#-klasser och databasen
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
  // Blir tabellen Products
  public DbSet<Product> Products => Set<Product>();

  // Blir tabellen Categories
  public DbSet<Category> Categories => Set<Category>();

  // Blir tabellen Carts
  public DbSet<Cart> Carts => Set<Cart>();

  // Blir tabellen CartItems
  public DbSet<CartItem> CartItems => Set<CartItem>();

  // Regler som inte går att sätta med attribut direkt på modellen
  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    // Lagra priser med 2 decimaler, t.ex. 1299.99
    modelBuilder.Entity<Product>()
      .Property(product => product.Price)
      .HasPrecision(18, 2);

    // Två produkter kan aldrig dela samma UrlSlug
    modelBuilder.Entity<Product>()
      .HasIndex(product => product.UrlSlug)
      .IsUnique();

    // Två kategorier kan aldrig dela samma UrlSlug
    modelBuilder.Entity<Category>()
      .HasIndex(category => category.UrlSlug)
      .IsUnique();

    // En produkt kan bara finnas en gång i en varukorg, ett andra tillägg ökar antalet på samma rad
    modelBuilder.Entity<CartItem>()
      .HasIndex(cartItem => new { cartItem.CartId, cartItem.ProductId })
      .IsUnique();
  }
}

