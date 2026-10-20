using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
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

    // POST /api/categories - create a category, 201 if created, 400 if validation fails.
    app.MapPost("/api/categories", async (CreateCategoryDto createCategoryDto, CategoryService categoryService) =>
    {
      // Collects  all validation errors. Key = field name
      Dictionary<string, string[]> errors = [];

      if (string.IsNullOrWhiteSpace(createCategoryDto.Name))
      {
        errors["name"] = ["Name is required."];
      }
      else if (createCategoryDto.Name.Length > 100)
      {
        errors["name"] = ["Name can be at most 100 characters."];
      }
      else if (SlugHelper.CreateSlug(createCategoryDto.Name) == "")
      {
        errors["name"] = ["Name must contain at least one letter or digit."];
      }

      if (string.IsNullOrWhiteSpace(createCategoryDto.Image))
      {
        errors["image"] = ["Image is required."];
      }
      else if (createCategoryDto.Image.Length > 200)
      {
        errors["image"] = ["Image can be at most 200 characters."];
      }

      // Any errors so far: respond 400 with ProblemDetails and the errors
      if (errors.Count > 0)
      {
        return Results.ValidationProblem(errors);
      }

      CategoryDto? categoryDto = await categoryService.CreateCategoryAsync(createCategoryDto);

      // null means a category  with the same slug already exists
      if (categoryDto is null)
      {
        errors["name"] = ["A category with this name already exists."];

        return Results.ValidationProblem(errors);
      }

      // 201 Created, with the address of the new category in the location header
      return Results.Created($"/api/categories/{categoryDto.Id}", categoryDto);
    });

    // DELETE /api/categories/{id} - remove a category, 204 if deleted, 404 if it does not exist.
    app.MapDelete("/api/categories/{id:int}", async (int id, CategoryService categoryService) =>
    {
      // Ask the service to delete, it returns false when the id does not exist
      bool deleted = await categoryService.DeleteCategoryAsync(id);

      if (!deleted)
      {
        return Results.NotFound();
      }

      // 204 = success, nothing to send back.
      return Results.NoContent();
    });

    // POST /api/categories/{categoryId:int}/products/{productId:int} - add product to a category
    // 204 if added, 404 if the category or the product does not exist
    app.MapPost("/api/categories/{categoryId:int}/products/{productId:int}", async (int categoryId, int productId, CategoryService categoryService) =>
    {
      bool added = await categoryService.AddProductToCategoryAsync(categoryId, productId);

      if (!added)
      {
        return Results.NotFound();
      }

      return Results.NoContent();
    });

    // DELETE /api/categories/{categoryId:int}/products/{productId:int} - remove a product from category
    // 204 if removed, 404 if the category or the product does not exist or they are not connected
    app.MapDelete("/api/categories/{categoryId:int}/products/{productId:int}", async (int categoryId, int productId, CategoryService categoryService) =>
    {
      bool removed = await categoryService.RemoveProductFromCategoryAsync(categoryId, productId);

      if (!removed)
      {
        return Results.NotFound();
      }

      return Results.NoContent();
    });
    // PATCH /api/categories/{id} - change a category with a JSON Patch document
    // 200 with the whole updated category, 400 if the patch or the values are invalid, 404 if the category does not exist
    app.MapPatch("/api/categories/{id:int}", async (int id, JsonPatchDocument<UpdateCategoryDto>? patchDocument, CategoryService categoryService) =>
    {
      // An empty or missing body gives no patch document
      if (patchDocument is null)
      {
        Dictionary<string, string[]> bodyErrors = [];
        bodyErrors["patch"] = ["A JSON Patch document is required."];

        return Results.ValidationProblem(bodyErrors);
      }

      // The changeable fields of the category, null if it does not exist
      UpdateCategoryDto? updateCategoryDto = await categoryService.GetCategoryForUpdateAsync(id);

      if (updateCategoryDto is null)
      {
        return Results.NotFound();
      }

      // Collects all validation errors. Key = field name
      Dictionary<string, string[]> errors = [];

      // Apply the operations to the DTO. A bad operation (e.g. a path that does not exist) is reported to the callback
      List<string> patchErrors = [];

      patchDocument.ApplyTo(updateCategoryDto, jsonPatchError => patchErrors.Add(jsonPatchError.ErrorMessage));

      if (patchErrors.Count > 0)
      {
        errors["patch"] = patchErrors.ToArray();

        return Results.ValidationProblem(errors);
      }

      // Validate the patched values with the same rules as POST
      if (string.IsNullOrWhiteSpace(updateCategoryDto.Name))
      {
        errors["name"] = ["Name is required."];
      }
      else if (updateCategoryDto.Name.Length > 100)
      {
        errors["name"] = ["Name can be at most 100 characters."];
      }
      else if (SlugHelper.CreateSlug(updateCategoryDto.Name) == "")
      {
        errors["name"] = ["Name must contain at least one letter or digit."];
      }

      if (string.IsNullOrWhiteSpace(updateCategoryDto.Image))
      {
        errors["image"] = ["Image is required."];
      }
      else if (updateCategoryDto.Image.Length > 200)
      {
        errors["image"] = ["Image can be at most 200 characters."];
      }

      // Any errors: respond 400 with ProblemDetails and the errors
      if (errors.Count > 0)
      {
        return Results.ValidationProblem(errors);
      }

      CategoryDto? categoryDto = await categoryService.UpdateCategoryAsync(id, updateCategoryDto);

      // null means another category already has the slug the new name gives
      if (categoryDto is null)
      {
        errors["name"] = ["A category with this name already exists."];

        return Results.ValidationProblem(errors);
      }

      // 200 OK with the whole category, because the slug can change when the name changes
      return Results.Ok(categoryDto);
    })
    .Accepts<JsonPatchDocument<UpdateCategoryDto>>("application/json-patch+json", "application/json");
  }
}

