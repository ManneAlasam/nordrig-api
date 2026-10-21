namespace NordRig.Dtos;

// Det vi skickar till klienten. Product-entiteten exponeras aldrig direkt.
public record ProductDto
  (
  int Id,
  string Name,
  string Description,
  decimal Price,
  string Image,
  string UrlSlug
  );
