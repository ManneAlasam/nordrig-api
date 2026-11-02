using Microsoft.EntityFrameworkCore;
using NordRig.Data;
using NordRig.Dtos;
using NordRig.Models;

namespace NordRig.Services;

// Här ligger logiken för kategorier så att endpointsen kan hållas korta
public class CategoryService(ApplicationDbContext context)
{
  // Returnerar alla kategorier, var och en med sina produkter, som DTO:er
  public async Task<List<CategoryDto>> GetAllCategoriesAsync()
  {
    // Include hämtar produkterna också eftersom de ska med i svaret
    List<Category> categories = await context.Categories
      .Include(category => category.Products)
      .ToListAsync();

    List<CategoryDto> categoryDtos = [];

    // Gör om varje kategori till en DTO så att klienten aldrig får databasklasserna direkt
    foreach (Category category in categories)
    {

      // Gör först om kategorins produkter till ProductDto
      List<ProductDto> productDtos = [];

      foreach (Product product in category.Products)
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

      CategoryDto categoryDto = new CategoryDto(
        category.Id,
        category.Name,
        category.Image,
        category.UrlSlug,
        productDtos);

      categoryDtos.Add(categoryDto);
    }

    return categoryDtos;
  }

  // Returnerar en kategori med sina produkter, eller null om id:t inte finns
  public async Task<CategoryDto?> GetCategoryByIdAsync(int id)
  {
    // Include hämtar produkterna också. FirstOrDefault ger null om ingen kategori hittas
    Category? category = await context.Categories
      .Include(category => category.Products)
      .FirstOrDefaultAsync(category => category.Id == id);

    if (category is null)
    {
      return null;
    }

    // Gör först om kategorins produkter till ProductDto
    List<ProductDto> productDtos = [];

    foreach (Product product in category.Products)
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

    CategoryDto categoryDto = new CategoryDto(
      category.Id,
      category.Name,
      category.Image,
      category.UrlSlug,
      productDtos);

    return categoryDto;
  }

  // Returnerar kategorierna som matchar sluggen, som en lista med 0 eller 1 element
  public async Task<List<CategoryDto>> GetCategoriesBySlugAsync(string slug)
  {
    // Hämta kategorin med den här sluggen, inklusive dess produkter
    List<Category> categories = await context.Categories
      .Include(category => category.Products)
      .Where(category => category.UrlSlug == slug)
      .ToListAsync();

    List<CategoryDto> categoryDtos = [];

    foreach (Category category in categories)
    {
      // Gör först om kategorins produkter till ProductDto
      List<ProductDto> productDtos = [];

      foreach (Product product in category.Products)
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

      CategoryDto categoryDto = new CategoryDto(
        category.Id,
        category.Name,
        category.Image,
        category.UrlSlug,
        productDtos);

      categoryDtos.Add(categoryDto);
    }

    return categoryDtos;
  }

  // Skapar en kategori, returnerar null om en kategori med samma slug redan finns
  public async Task<CategoryDto?> CreateCategoryAsync(CreateCategoryDto createCategoryDto)
  {
    // Skapa sluggen från namnet. Namnet är redan kontrollerat i endpointen
    string slug = SlugHelper.CreateSlug(createCategoryDto.Name!);

    // Sluggen måste vara unik. Kontrollera om det redan finns en
    bool slugExists = await context.Categories.AnyAsync(category => category.UrlSlug == slug);

    if (slugExists)
    {
      return null;
    }

    Category category = new Category
    {
      Name = createCategoryDto.Name!,
      Image = createCategoryDto.Image!,
      UrlSlug = slug
    };

    // Lägg till den nya kategorin och spara den i databasen
    context.Categories.Add(category);
    await context.SaveChangesAsync();

    // Nu har databasen gett kategorin ett id. En ny kategori har inga produkter än
    CategoryDto categoryDto = new CategoryDto(
      category.Id,
      category.Name,
      category.Image,
      category.UrlSlug,
      []);

    return categoryDto;
  }

  // Raderar en kategori med id, returnerar false om den inte finns
  public async Task<bool> DeleteCategoryAsync(int id)
  {
    // Hämta själva kategorin från databasen, inte en DTO, eftersom den ska raderas
    Category? category = await context.Categories.FirstOrDefaultAsync(category => category.Id == id);

    // Inget att radera
    if (category is null)
    {
      return false;
    }

    // Markera den för borttagning och spara ändringen i databasen
    // Raderna i kopplingstabellen tas bort automatiskt (cascade), produkterna finns kvar
    context.Categories.Remove(category);
    await context.SaveChangesAsync();

    return true;
  }

  // Lägger till en produkt i en kategori, returnerar false om kategorin eller produkten inte finns
  public async Task<bool> AddProductToCategoryAsync(int categoryId, int productId)
  {
    // Ladda kategorin med dess produkter så vi kan se vad den redan innehåller
    Category? category = await context.Categories
      .Include(category => category.Products)
      .FirstOrDefaultAsync(category => category.Id == categoryId);

    Product? product = await context.Products
      .FirstOrDefaultAsync(product => product.Id == productId);

    // Saknas någon av dem finns det inget att koppla ihop
    if (category is null || product is null)
    {
      return false;
    }

    bool alreadyInCategory = category.Products.Any(existingProduct => existingProduct.Id == productId);

    if (!alreadyInCategory)
    {
      // EF lägger till en rad i kopplingstabellen när vi lägger till i samlingen och sparar
      category.Products.Add(product);
      await context.SaveChangesAsync();
    }

    return true;
  }

  // Tar bort en produkt från en kategori, returnerar false om kategorin inte finns
  // eller om produkten inte finns i kategorin
  public async Task<bool> RemoveProductFromCategoryAsync(int categoryId, int productId)
  {
    // Ladda kategorin med dess produkter så vi kan se vad den redan innehåller
    Category? category = await context.Categories
      .Include(category => category.Products)
      .FirstOrDefaultAsync(category => category.Id == categoryId);

    if (category is null)
    {
      return false;
    }

    // Hitta produkten bland den här kategorins produkter
    Product? product = category.Products
      .FirstOrDefault(existingProduct => existingProduct.Id == productId);

    // Finns inte produkten, eller ligger den inte i kategorin, finns det inget att ta bort
    if (product is null)
    {
      return false;
    }

    // När vi tar bort från listan raderas raden i kopplingstabellen, själva produkten finns kvar
    category.Products.Remove(product);
    await context.SaveChangesAsync();

    return true;
  }

  public async Task<UpdateCategoryDto?> GetCategoryForUpdateAsync(int id)
  {
    Category? category = await context.Categories.FirstOrDefaultAsync(category => category.Id == id);

    if (category is null)
    {
      return null;
    }

    // Kopiera bara de fält som en klient får ändra (inte id, inte slug, inte produkter)
    UpdateCategoryDto updateCategoryDto = new UpdateCategoryDto
    {
      Name = category.Name,
      Image = category.Image
    };

    return updateCategoryDto;
  }

  // Sparar de patchade värdena och returnerar den uppdaterade kategorin, med sina produkter, som DTO
  // Returnerar null om kategorin inte finns eller om det nya namnet ger en slug som en annan kategori redan har
  public async Task<CategoryDto?> UpdateCategoryAsync(int id, UpdateCategoryDto updateCategoryDto)
  {
    // Hämta själva kategorin så att vi kan ändra den. Include hämtar produkterna eftersom de ska med i svaret
    Category? category = await context.Categories
      .Include(category => category.Products)
      .FirstOrDefaultAsync(category => category.Id == id);

    if (category is null)
    {
      return null;
    }

    // Sluggen följer namnet. Värdena är redan kontrollerade i endpointen
    string slug = SlugHelper.CreateSlug(updateCategoryDto.Name!);

    // En annan kategori (inte den här) får inte redan använda sluggen
    bool slugTaken = await context.Categories.AnyAsync(other => other.UrlSlug == slug && other.Id != id);

    if (slugTaken)
    {
      return null;
    }

    category.Name = updateCategoryDto.Name!;
    category.Image = updateCategoryDto.Image!;
    category.UrlSlug = slug;

    // EF Core märker själv vad som har ändrats och skickar en UPDATE till databasen
    await context.SaveChangesAsync();

    // Gör först om kategorins produkter till ProductDto
    List<ProductDto> productDtos = [];

    foreach (Product product in category.Products)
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

    CategoryDto categoryDto = new CategoryDto(
      category.Id,
      category.Name,
      category.Image,
      category.UrlSlug,
      productDtos);

    return categoryDto;
  }
}
