namespace NordRig.Dtos;

// Det klienten skickar när en kategori skapas
// Inget id (databasen skapar det) och ingen slug (backend genererar den från namnet)
// Inget "required" här, så att ett saknat värde ger vårt eget valideringsfel
public record CreateCategoryDto(
  string? Name,
  string? Image);
