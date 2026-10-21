using System.ComponentModel.DataAnnotations;

namespace NordRig.Models;

// Entitet som mappas till tabellen Products i databasen
public class Product
{
  // Primärnyckel, databasen genererar den automatiskt
  public int Id { get; set; }

  [MaxLength(100)]
  public required string Name { get; set; }

  [MaxLength(1000)]
  public required string Description { get; set; }

  // decimal används för pengar eftersom det räknar exakt
  public decimal Price { get; set; }

  [MaxLength(200)]
  public required string Image { get; set; }

  // Genereras i backend, t.ex. "Crucial P310 SSD 1TB" blir "crucial-p310-ssd-1tb"
  [MaxLength(120)]
  public required string UrlSlug { get; set; }

  // Många-till-många: en produkt kan ligga i många kategorier
  public List<Category> Categories { get; set; } = [];
}

