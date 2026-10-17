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
    // Include loads the related products too, otherwise Products would be empty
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
}
