namespace NordRig.Models;

// En rad i en varukorg: en produkt och hur många av den, mappas till tabellen CartItems
public class CartItem
{
  public int Id { get; set; }

  // Främmande nyckel till varukorgen som den här raden tillhör
  public int CartId { get; set; }

  // Främmande nyckel till produkten samt själva produkten så att vi kan läsa dess namn och pris
  public int ProductId { get; set; }
  public required Product Product { get; set; }
  public int Quantity { get; set; }
}
