namespace NordRig.Models;

// Varukorgsentitet, mappas till tabellen Carts
public class Cart
{
  public int Id { get; set; }

  // En varukorg har många rader, en rad per produkt (en-till-många)
  public List<CartItem> Items { get; set; } = [];
}
