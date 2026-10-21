namespace NordRig.Dtos;

// En hel varukorg så som klienten ser den. TotalPrice = summan av alla LineTotal
public record CartDto(int Id, List<CartItemDto> Items, decimal TotalPrice);

