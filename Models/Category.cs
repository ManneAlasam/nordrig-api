using System.ComponentModel.DataAnnotations;

namespace NordRig.Models;

// Category entity, maps to the Categories table
public class Category
{
  public int Id { get; set; }

  // Display name, e.g. "Tangentbord"
  [MaxLength(100)]
  public required string Name { get; set; }

  // Image file name or url
  [MaxLength(200)]
  public required string Image { get; set; }

  // Slug used in urls,  generated from name
  [MaxLength(120)]
  public required string UrlSlug { get; set; }

  // Many-to-many: one category has many products
  public List<Product> Products { get; set; } = [];
}
