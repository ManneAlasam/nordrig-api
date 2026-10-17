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
    // GET /api/categories?slug=... returns a list with 0 or 1 categories that match the slug
    app.MapGet("/api/categories", async (string? slug, CategoryService categoryService) =>
    {
      // No slug in the query string: return all categories
      if (string.IsNullOrWhiteSpace(slug))
      {
        List<CategoryDto> allCategoryDtos = await categoryService.GetAllCategoriesAsync();

        return Results.Ok(allCategoryDtos);
      }

      // Always 200 OK. The list is empty if no category has a slug
      List<CategoryDto> categoryDtos = await categoryService.GetCategoriesBySlugAsync(slug);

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
