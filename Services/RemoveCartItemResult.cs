namespace NordRig.Services;

// The possible outcomes when removing a row from a cart
public enum RemoveCartItemResult
{
  Removed,
  CartNotFound,
  ItemNotFound
}
