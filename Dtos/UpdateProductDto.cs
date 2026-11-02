namespace NordRig.Dtos;

// De fält på en produkt som kan ändras med PATCH. Inte id och inte slug (den följer namnet)
// Det är en class med get/set (inte en record) så att JSON Patch kan ändra värdena
// Inget "required" här, så att ett saknat värde eller null ger vårt eget valideringsfel
public class UpdateProductDto
{
  public string? Name { get; set; }
  public string? Description { get; set; }
  public decimal Price { get; set; }
  public string? Image { get; set; }
}
