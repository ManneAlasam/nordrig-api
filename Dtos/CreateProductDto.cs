namespace NordRig.Dtos;

// Det klienten skickar när en produkt skapas
// Inget id (databasen skapar det) och ingen slug (backend genererar den från namnet).
// Inget "required" här: ett saknat värde ska ge vårt eget valideringsfel.
public record CreateProductDto(
  string? Name,
  string? Description,
  decimal Price,
  string? Image);
