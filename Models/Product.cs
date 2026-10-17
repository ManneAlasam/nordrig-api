using System.ComponentModel.DataAnnotations;

namespace NordRig.Models;

// Entity that maps to the Products table in the database
public class Product
{
  // Primary key, the database generates it automatically
  public int Id { get; set; }

  [MaxLength(100)]
  public required string Name { get; set; }

  [MaxLength(1000)]
  public required string Description { get; set; }

  // decimal is used for money because it calculates exactly
  public decimal Price { get; set; }

  [MaxLength(200)]
  public required string Image { get; set; }

  // Generated in the backend, e.g. "Crucial P310 SSD 1TB" becomes "crucial-p310-ssd-1tb"
  [MaxLength(120)]
  public required string UrlSlug { get; set; }

  // Many-to-many: one product can be in many categories
  public List<Category> Categories { get; set; } = [];
}

