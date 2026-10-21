using Microsoft.EntityFrameworkCore;
using NordRig.Data;
using NordRig.Dtos;
using NordRig.Models;

namespace NordRig.Services;

// Innehåller logiken för produkter så att endpointsen förblir tunna
public class ProductService(ApplicationDbContext context)
{
  // Returnerar en sida med produkter från databasen som DTO:er
  public async Task<List<ProductDto>> GetAllProductsAsync(int page, int pageSize)
  {
    // OrderBy behövs så att sidorna alltid kommer i samma ordning
    // Skip hoppar över produkterna på tidigare sidor. Take väljer produkterna för den här sidan
    List<Product> products = await context.Products
      .OrderBy(product => product.Id)
      .Skip((page - 1) * pageSize)
      .Take(pageSize)
      .ToListAsync();

    List<ProductDto> productDtos = [];

    // Mappa varje entitet till en DTO så att entiteten aldrig exponeras för klienten.
    foreach (Product product in products)
    {
      ProductDto productDto = new ProductDto(
        product.Id,
        product.Name,
        product.Description,
        product.Price,
        product.Image,
        product.UrlSlug);

      productDtos.Add(productDto);
    }

    return productDtos;
  }

  // Returnerar en produkt med id, eller null om den inte finns
  public async Task<ProductDto?> GetProductByIdAsync(int id)
  {
    // FirstOrDefaultAsync returnerar första träffen, eller null om inget matchar
    Product? product = await context
      .Products
      .FirstOrDefaultAsync(product => product.Id == id);

    if (product == null)
    {
      return null;
    }

    ProductDto productDto = new ProductDto(
      product.Id,
      product.Name,
      product.Description,
      product.Price,
      product.Image,
      product.UrlSlug);

    return productDto;
  }

  // Returnerar en lista med produkten som har den angivna sluggen (0 eller 1 element)
  public async Task<List<ProductDto>> GetProductsBySlugAsync(string slug)
  {
    // Sluggen är unik så frågan returnerar högst en produkt
    List<Product> products = await context.Products
      .Where(product => product.UrlSlug == slug)
      .ToListAsync();

    List<ProductDto> productDtos = [];

    foreach (Product product in products)
    {
      ProductDto productDto = new ProductDto(
        product.Id,
        product.Name,
        product.Description,
        product.Price,
        product.Image,
        product.UrlSlug);

      productDtos.Add(productDto);
    }

    return productDtos;
  }

  // Skapar en produkt och returnerar den som DTO
  // Returnerar null om en produkt med samma slug redan finns
  public async Task<ProductDto?> CreateProductAsync(CreateProductDto createProductDto)
  {
    // Generera sluggen från namnet. Namnet valideras i endpointen innan detta körs.
    string slug = SlugHelper.CreateSlug(createProductDto.Name!);

    // Sluggen måste vara unik. Kontrollera om det redan finns en
    bool slugExists = await context.Products.AnyAsync(product => product.UrlSlug == slug);

    if (slugExists)
    {
      return null;
    }

    Product product = new Product
    {
      Name = createProductDto.Name!,
      Description = createProductDto.Description!,
      Price = createProductDto.Price,
      Image = createProductDto.Image!,
      UrlSlug = slug
    };

    // Lägg till den nya produkten och spara den i databasen
    context.Products.Add(product);
    await context.SaveChangesAsync();

    // Databasen har nu skapat id:t och det kan returneras.
    ProductDto productDto = new ProductDto(
      product.Id,
      product.Name,
      product.Description,
      product.Price,
      product.Image,
      product.UrlSlug);

    return productDto;
  }

  // Raderar en produkt med id, returnerar false om den inte finns
  public async Task<bool> DeleteProductAsync(int id)
  {
    // Slå upp produkt-entiteten (vi behöver själva entiteten, inte DTO:n)
    Product? product = await context.Products.FirstOrDefaultAsync(p => p.Id == id);

    // Inget att radera
    if (product is null)
    {
      return false;
    }

    // Markera entiteten för borttagning och skriv det till databasen
    context.Products.Remove(product);
    await context.SaveChangesAsync();

    return true;
  }


  // Returnerar produktens ändringsbara fält för PATCH, eller null om produkten inte finns.
  public async Task<UpdateProductDto?> GetProductForUpdateAsync(int id)
  {
    Product? product = await context.Products.FirstOrDefaultAsync(product => product.Id == id);

    if (product is null)
    {
      return null;
    }

    // Kopiera bara de fält som en klient får ändra (inte id, inte slug)
    UpdateProductDto updateProductDto = new UpdateProductDto
    {
      Name = product.Name,
      Description = product.Description,
      Price = product.Price,
      Image = product.Image
    };

    return updateProductDto;
  }

  // Sparar de patchade värdena och returnerar den uppdaterade produkten som DTO
  // Returnerar null om produkten inte finns eller om det nya namnet ger en slug som en annan produkt redan har
  public async Task<ProductDto?> UpdateProductAsync(int id, UpdateProductDto updateProductDto)
  {
    // Vi behöver själva entiteten för att ändra den
    Product? product = await context.Products.FirstOrDefaultAsync(product => product.Id == id);

    if (product is null)
    {
      return null;
    }

    // Sluggen följer namnet. Värdena valideras i endpointen innan detta körs.
    string slug = SlugHelper.CreateSlug(updateProductDto.Name!);

    // En annan produkt (inte den här) får inte redan använda sluggen
    bool slugTaken = await context.Products.AnyAsync(other => other.UrlSlug == slug && other.Id != id);

    if (slugTaken)
    {
      return null;
    }

    product.Name = updateProductDto.Name!;
    product.Description = updateProductDto.Description!;
    product.Price = updateProductDto.Price;
    product.Image = updateProductDto.Image!;
    product.UrlSlug = slug;

    // EF märker att den spårade entiteten ändrats och skriver en UPDATE
    await context.SaveChangesAsync();

    ProductDto productDto = new ProductDto(
      product.Id,
      product.Name,
      product.Description,
      product.Price,
      product.Image,
      product.UrlSlug);

    return productDto;

  }
}
