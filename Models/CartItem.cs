namespace NordRig.Models;

// One row in a cart: a product and how many of it, maps to the CartItems table
public class CartItem
{
  public int Id { get; set; }

  // Foreign key to the cart this row belongs to
  public int CartId { get; set; }

  // Foregn key to the product and the producct itself so we can read its name and price
  public int ProductId { get; set; }
  public required Product Product { get; set; }
  public int Quantity { get; set; }
}
