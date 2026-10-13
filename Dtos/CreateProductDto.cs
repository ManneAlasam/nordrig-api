namespace NordRig.Dtos;

// What the client send when creating a product
// No id (database creates it) and no slug (the backend generates it from the name).
// No "required" here: a missing value should give our own validation error.
public record CreateProductDto(
  string? Name,
  string? Description,
  decimal Price,
  string? Image);
