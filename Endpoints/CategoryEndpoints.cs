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

    // GET /api/categories/{id:int} - returns one category, 404 if the id does not exist
    app.MapGet("/api/categories/{id:int}", async (int id, CategoryService categoryService) =>
    {
      // THe service returns null when the category does not exist
      CategoryDto? categoryDto = await categoryService.GetCategoryByIdAsync(id);

      if (categoryDto is null)
      {
        return Results.NotFound();
      }

      return Results.Ok(categoryDto);
    });
  }
}
