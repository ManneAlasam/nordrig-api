namespace NordRig.Dtos;

// Det här är det klienten får tillbaka. Product-klassen från databasen skickas aldrig ut direkt
public record ProductDto
  (
  int Id,
  string Name,
  string Description,
  decimal Price,
  string Image,
  string UrlSlug
  );
