using Microsoft.EntityFrameworkCore;
using NordRig.Data;
using NordRig.Dtos;
using NordRig.Models;

namespace NordRig.Services;

// Innehåller logiken för kategorier så att endpointsen förblir tunna
public class CategoryService(ApplicationDbContext context)
{
  // Returnerar alla kategorier, var och en med sina produkter, som DTO:er
  public async Task<List<CategoryDto>> GetAllCategoriesAsync()
  {
    // Include laddar produkterna, svaret innehåller dem
    List<Category> categories = await context.Categories
      .Include(category => category.Products)
      .ToListAsync();

    List<CategoryDto> categoryDtos = [];

    // Mappa varje kategori-entitet till en DTO så att ingen entitet exponeras för klienten
    foreach (Category category in categories)
    {

      // Mappa kategorins produkter till ProductDto först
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
    // Include laddar de relaterade produkterna också, FirstOrDefault ger null om ingen hittas
    Category? category = await context.Categories
      .Include(category => category.Products)
      .FirstOrDefaultAsync(category => category.Id == id);

    if (category is null)
    {
      return null;
    }

    // Mappa kategorins produkter till ProductDto först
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
      // Mappa kategorins produkter till ProductDto först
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
    // Generera sluggen från namnet. Namnet valideras i endpointen innan detta körs.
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

    // Databasen har nu skapat id:t. En ny kategori har inga produkter än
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
    // Slå upp kategori-entiteten (vi behöver själva entiteten, inte en DTO)
    Category? category = await context.Categories.FirstOrDefaultAsync(category => category.Id == id);

    // Inget att radera
    if (category is null)
    {
      return false;
    }

    // Markera entiteten för borttagning och skriv det till databasen
    // Raderna i kopplingstabellen tas bort automatiskt (cascade), produkterna finns kvar
    context.Categories.Remove(category);
    await context.SaveChangesAsync();

    return true;
  }

  // Lägger till en produkt i en kategori, returnerar false om kategorin eller produkten inte finns.
  public async Task<bool> AddProductToCategoryAsync(int categoryId, int productId)
  {
    // Ladda kategorin med dess produkter så vi kan se vad den redan innehåller
    Category? category = await context.Categories
      .Include(category => category.Products)
      .FirstOrDefaultAsync(category => category.Id == categoryId);

    Product? product = await context.Products
      .FirstOrDefaultAsync(product => product.Id == productId);

    // Någon av dem saknas: inget att koppla ihop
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

    // Produkten finns inte eller ingår inte i kategorin: inget att ta bort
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
    // Vi behöver själva entiteten för att ändra den. Include laddar produkterna, svaret innehåller dem
    Category? category = await context.Categories
      .Include(category => category.Products)
      .FirstOrDefaultAsync(category => category.Id == id);

    if (category is null)
    {
      return null;
    }

    // Sluggen följer namnet. Värdena valideras i endpointen innan detta körs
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

    // EF märker att den spårade entiteten ändrats och skriver en UPDATE
    await context.SaveChangesAsync();

    // Mappa kategorins produkter till ProductDto först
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
