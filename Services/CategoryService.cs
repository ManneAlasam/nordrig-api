using Microsoft.EntityFrameworkCore;
using NordRig.Data;
using NordRig.Dtos;
using NordRig.Models;

namespace NordRig.Services;

// Contains the logic for categories so the endpoints stay thin
public class CategoryService(ApplicationDbContext context)
{
  // Returns all categories, each with its products, as DTOs
  public async Task<List<CategoryDto>> GetAllCategoriesAsync()
  {
    // Include loads the products, the response contains them
    List<Category> categories = await context.Categories
      .Include(category => category.Products)
      .ToListAsync();

    List<CategoryDto> categoryDtos = [];

    // Map each category entity to a DTO so no entity is exposed to the client
    foreach (Category category in categories)
    {

      // Map the category products to ProductDto first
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

  // Returns one category with its products, or null if the id does not exist
  public async Task<CategoryDto?> GetCategoryByIdAsync(int id)
  {
    // Include loads the related products too, FirstOrDefault gives null if not found
    Category? category = await context.Categories
      .Include(category => category.Products)
      .FirstOrDefaultAsync(category => category.Id == id);

    if (category is null)
    {
      return null;
    }

    // Map the category products to productDto first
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

  // Returns the categories matching the slug, as a list with 0 or 1 items
  public async Task<List<CategoryDto>> GetCategoriesBySlugAsync(string slug)
  {
    // Fetch the category with this slug, including its products
    List<Category> categories = await context.Categories
      .Include(category => category.Products)
      .Where(category => category.UrlSlug == slug)
      .ToListAsync();

    List<CategoryDto> categoryDtos = [];

    foreach (Category category in categories)
    {
      // Map the category products to ProductDto first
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

  // Creates a category, returns null if a category with the same slug already exists
  public async Task<CategoryDto?> CreateCategoryAsync(CreateCategoryDto createCategoryDto)
  {
    // Generate the slug from the name. Name is validated in the endpoint before this runs.
    string slug = SlugHelper.CreateSlug(createCategoryDto.Name!);

    // The slug must be unique. Check if one already exists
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

    // Add the new category and save it to the database
    context.Categories.Add(category);
    await context.SaveChangesAsync();

    // The database has now created the id. A new category has no products yet
    CategoryDto categoryDto = new CategoryDto(
      category.Id,
      category.Name,
      category.Image,
      category.UrlSlug,
      []);

    return categoryDto;
  }

  // Deletes a category by id, returns false if it does not exist
  public async Task<bool> DeleteCategoryAsync(int id)
  {
    // Look up the category entity (we need the entity itself, not a DTO)
    Category? category = await context.Categories.FirstOrDefaultAsync(category => category.Id == id);

    // Nothing to delete
    if (category is null)
    {
      return false;
    }

    // Mark the entity for removal and write it to the database
    // The rows in the join table are removed automatically (cascade), the products stay
    context.Categories.Remove(category);
    await context.SaveChangesAsync();

    return true;
  }

  // Adds a product to a category, returns false if the category or the product does not exist.
  public async Task<bool> AddProductToCategoryAsync(int categoryId, int productId)
  {
    // Load the category with its products so we can see what it already contains
    Category? category = await context.Categories
      .Include(category => category.Products)
      .FirstOrDefaultAsync(category => category.Id == categoryId);

    Product? product = await context.Products
      .FirstOrDefaultAsync(product => product.Id == productId);

    // Either one is missing: nothing to connect
    if (category is null || product is null)
    {
      return false;
    }

    bool alreadyInCategory = category.Products.Any(existingProduct => existingProduct.Id == productId);

    if (!alreadyInCategory)
    {
      // EF adds a row in the join table when we add to the collection and save
      category.Products.Add(product);
      await context.SaveChangesAsync();
    }

    return true;
  }

  // Removes a product from a category, returns false if the category does not exist
  // or the product is not in the category
  public async Task<bool> RemoveProductFromCategoryAsync(int categoryId, int productId)
  {
    // Load the category with its products so we can see what it already contains
    Category? category = await context.Categories
      .Include(category => category.Products)
      .FirstOrDefaultAsync(category => category.Id == categoryId);

    if (category is null)
    {
      return false;
    }

    // Find the product among the products of this category
    Product? product = category.Products
      .FirstOrDefault(existingProduct => existingProduct.Id == productId);

    // The product does not exist or it is not in this category: nothing to remove
    if (product is null)
    {
      return false;
    }

    // Removing from the list deletes the row in the join table, the product itself stays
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

    // Copy only the fields a client is allowed to change (not id, not slug, not products)
    UpdateCategoryDto updateCategoryDto = new UpdateCategoryDto
    {
      Name = category.Name,
      Image = category.Image
    };

    return updateCategoryDto;
  }

  // Saves the patched values and returns the updated category, with its products, as a DTO
  // Returns null if the category does not exist or if the new name gives a slug another category already has
  public async Task<CategoryDto?> UpdateCategoryAsync(int id, UpdateCategoryDto updateCategoryDto)
  {
    // We need the entity itself to change it. Include loads he product, the respone contains them
    Category? category = await context.Categories
      .Include(category => category.Products)
      .FirstOrDefaultAsync(category => category.Id == id);

    if (category is null)
    {
      return null;
    }

    // The slug follows the name. The values are validated in the endpoint before this runs
    string slug = SlugHelper.CreateSlug(updateCategoryDto.Name!);

    // Another category (not this one) must not already use the slug
    bool slugTaken = await context.Categories.AnyAsync(other => other.UrlSlug == slug && other.Id != id);

    if (slugTaken)
    {
      return null;
    }

    category.Name = updateCategoryDto.Name!;
    category.Image = updateCategoryDto.Image!;
    category.UrlSlug = slug;

    // EF notices that the tracked entity changed and writes and UPDATE
    await context.SaveChangesAsync();

    // Map the category products to ProductDto first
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
