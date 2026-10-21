namespace NordRig.Dtos;

// The body of PUT /api/carts/{id}/items/{productId}: the new quantity for the row
public record UpdateCartItemDto(int Quantity);
