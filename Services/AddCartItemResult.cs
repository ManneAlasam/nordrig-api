namespace NordRig.Services;

// The possible outcomes when adding a product to cart
public enum AddCartItemResult
{
  Added,
  CartNotFound,
  ProductNotFound,
  QuantityTooHigh
}
