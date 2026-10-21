namespace NordRig.Services;

// De möjliga utfallen när en rad tas bort från en varukorg
public enum RemoveCartItemResult
{
  Removed,
  CartNotFound,
  ItemNotFound
}
