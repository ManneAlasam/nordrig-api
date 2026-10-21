namespace NordRig.Dtos;

// A whole cart as the client sees it. TotalPrice = the sum of all LineTotal
public record CartDto(int Id, List<CartItemDto> Items, decimal TotalPrice);

