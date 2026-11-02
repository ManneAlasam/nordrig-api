namespace NordRig.Dtos;

// De fält på en kategori som kan ändras med PATCH. Inte id, inte slug
// och inte produkterna (de ändras med rutterna för att lägga till/ta bort produkt)
// Det är en class med get/set (inte record) så att JSON Patch kan ändra värdena
// Inget "required" här, så att ett saknat värde eller null ger vårt eget valideringsfel
public class UpdateCategoryDto
{
  public string? Name { get; set; }
  public string? Image { get; set; }
}
