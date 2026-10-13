using System.ComponentModel.DataAnnotations;

namespace NordRig.Models;

public class Product
{
  public int Id { get; set; }

  [MaxLength(100)]
  public required string Name { get; set; }

  [MaxLength(1000)]
  public required string Description { get; set; }

  public decimal Price { get; set; }

  [MaxLength(200)]
  public required string Image { get; set; }

  [MaxLength(120)]
  public required string UrlSlug { get; set; }
}
