namespace NordRig.Dtos;

// Body för PUT /api/carts/{id}/items/{productId}: det nya antalet för raden
public record UpdateCartItemDto(int Quantity);
