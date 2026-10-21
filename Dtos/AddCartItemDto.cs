namespace NordRig.Dtos;

// The body of POST /api/carts/{id}/items: which product and how many
public record AddCartItemDto(int ProductId, int Quantity);
