namespace NordRig.Dtos;

// What we send to the client. The Product entity is never exposed directly.
public record ProductDto
  (
  int Id,
  string Name,
  string Description,
  decimal Price,
  string Image,
  string UrlSlug
  );

