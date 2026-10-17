using NordRig.Dtos;
using NordRig.Services;

namespace NordRig.Endpoints;

// Holds all category routes
public static class CategoryEndpoints
{
  // Extension method so Program.cs can call app.MapCategoryEndpoints()
  public static void MapCategoryEndpoints(this WebApplication app)
  {
    // GET /api/categories - returns all categories with their products
    app.MapGet("/api/categories", async (CategoryService categoryService) =>
    {
      List<CategoryDto> categoryDtos = await categoryService.GetAllCategoriesAsync();

      return Results.Ok(categoryDtos);
    });
  }
}
