namespace NordRig.Dtos;

// Det klienten skickar till PUT /api/carts/{id}/items/{productId}: det nya antalet för raden
public record UpdateCartItemDto(int Quantity);
