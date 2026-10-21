namespace NordRig.Dtos;

// One row in a cart as the client sees it. LineTotal = Price * Quantity
public record CartItemDto(int ProductId, string Name, decimal Price, int Quantity, decimal LineTotal);
