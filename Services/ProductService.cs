using Microsoft.EntityFrameworkCore;
using NordRig.Data;
using NordRig.Dtos;
using NordRig.Models;

namespace NordRig.Services;

// Här ligger logiken för produkter så att endpointsen kan hållas korta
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

    // Gör om varje produkt till en DTO så att klienten aldrig får databasklassen direkt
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
    // Skapa sluggen från namnet. Namnet är redan kontrollerat i endpointen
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

    // Nu har databasen gett produkten ett id som vi kan skicka tillbaka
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
    // Hämta själva produkten från databasen, inte en DTO, eftersom den ska raderas
    Product? product = await context.Products.FirstOrDefaultAsync(p => p.Id == id);

    // Inget att radera
    if (product is null)
    {
      return false;
    }

    // Markera den för borttagning och spara ändringen i databasen
    context.Products.Remove(product);
    await context.SaveChangesAsync();

    return true;
  }


  // Returnerar produktens ändringsbara fält för PATCH, eller null om produkten inte finns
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
    // Hämta själva produkten så att vi kan ändra den
    Product? product = await context.Products.FirstOrDefaultAsync(product => product.Id == id);

    if (product is null)
    {
      return null;
    }

    // Sluggen följer namnet. Värdena är redan kontrollerade i endpointen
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

    // EF Core märker själv vad som har ändrats och skickar en UPDATE till databasen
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
