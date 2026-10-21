namespace NordRig.Dtos;

// En rad i en varukorg så som klienten ser den. LineTotal = Price * Quantity
public record CartItemDto(int ProductId, string Name, decimal Price, int Quantity, decimal LineTotal);
