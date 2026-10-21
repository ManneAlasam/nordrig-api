namespace NordRig.Services;

// De möjliga utfallen när en produkt läggs i varukorgen
public enum AddCartItemResult
{
  Added,
  CartNotFound,
  ProductNotFound,
  QuantityTooHigh
}
