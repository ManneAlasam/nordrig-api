using System.ComponentModel.DataAnnotations;

namespace NordRig.Models;

// Kategori-entitet, mappas till tabellen Categories
public class Category
{
  public int Id { get; set; }

  // Visningsnamn, t.ex. "Tangentbord"
  [MaxLength(100)]
  public required string Name { get; set; }

  // Bildfilens namn eller url
  [MaxLength(200)]
  public required string Image { get; set; }

  // Slug som används i urls, genereras från namnet
  [MaxLength(120)]
  public required string UrlSlug { get; set; }

  // Många-till-många: en kategori har många produkter
  public List<Product> Products { get; set; } = [];
}
