namespace NordRig.Models;

// Cart entity, maps to the Carts table
public class Cart
{
  public int Id { get; set; }

  // One cart has many rows, one row per product (One-to-many)
  public List<CartItem> Items { get; set; } = [];
}
