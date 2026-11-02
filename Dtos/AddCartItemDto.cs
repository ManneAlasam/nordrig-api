namespace NordRig.Dtos;

// Det klienten skickar till POST /api/carts/{id}/items: vilken produkt och hur många
public record AddCartItemDto(int ProductId, int Quantity);
