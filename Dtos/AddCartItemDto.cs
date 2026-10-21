namespace NordRig.Dtos;

// Body för POST /api/carts/{id}/items: vilken produkt och hur många
public record AddCartItemDto(int ProductId, int Quantity);
