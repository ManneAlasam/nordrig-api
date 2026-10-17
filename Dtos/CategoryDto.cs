namespace NordRig.Dtos;

// What the API returns for a category, including its products
public record CategoryDto(
  int Id,
  string Name,
  string Image,
  string UrlSlug,
  List<ProductDto> Products);
