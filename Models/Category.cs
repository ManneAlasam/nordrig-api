using System.ComponentModel.DataAnnotations;

namespace NordRig.Models;

// En kategori. Blir tabellen Categories i databasen
public class Category
{
  public int Id { get; set; }

  // Namnet som visas, t.ex. "Grafikkort"
  [MaxLength(100)]
  public required string Name { get; set; }

  // Bildfilens namn eller url
  [MaxLength(200)]
  public required string Image { get; set; }

  // Slug som används i urls, genereras från namnet
  [MaxLength(120)]
  public required string UrlSlug { get; set; }

  // Många-till-många, en kategori kan innehålla många produkter
  public List<Product> Products { get; set; } = [];
}
