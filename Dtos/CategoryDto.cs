namespace NordRig.Dtos;

// Det API:et returnerar för en kategori, inklusive dess produkter
public record CategoryDto(
  int Id,
  string Name,
  string Image,
  string UrlSlug,
  List<ProductDto> Products);
