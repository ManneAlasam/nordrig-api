using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using NordRig.Dtos;
using NordRig.Services;

namespace NordRig.Endpoints;

// Innehåller alla kategorirutter
public static class CategoryEndpoints
{
  // Gör så att vi kan skriva app.MapCategoryEndpoints() i Program.cs (extension method)
  public static void MapCategoryEndpoints(this WebApplication app)
  {
    // GET /api/categories - returnerar alla kategorier med deras produkter
    // GET /api/categories?slug=... returnerar en lista med 0 eller 1 kategorier som matchar sluggen
    app.MapGet("/api/categories", async (string? slug, CategoryService categoryService) =>
    {
      // Om ingen slug skickas med i URL:en returneras alla kategorier
      if (string.IsNullOrWhiteSpace(slug))
      {
        List<CategoryDto> allCategoryDtos = await categoryService.GetAllCategoriesAsync();

        return Results.Ok(allCategoryDtos);
      }

      // Alltid 200 OK. Listan är tom om ingen kategori har sluggen
      List<CategoryDto> categoryDtos = await categoryService.GetCategoriesBySlugAsync(slug);

      return Results.Ok(categoryDtos);
    });

    // GET /api/categories/{id:int} - returnerar en kategori, 404 om id:t inte finns
    app.MapGet("/api/categories/{id:int}", async (int id, CategoryService categoryService) =>
    {
      // Servicen returnerar null när kategorin inte finns
      CategoryDto? categoryDto = await categoryService.GetCategoryByIdAsync(id);

      if (categoryDto is null)
      {
        return Results.NotFound();
      }

      return Results.Ok(categoryDto);
    });

    // POST /api/categories - skapa en kategori, 201 om den skapades, 400 om valideringen misslyckas
    app.MapPost("/api/categories", async (CreateCategoryDto createCategoryDto, CategoryService categoryService) =>
    {
      // Här samlas alla valideringsfel, med fältets namn som nyckel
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

      // Finns det några fel så här långt svarar vi 400 och skickar med felen (ProblemDetails)
      if (errors.Count > 0)
      {
        return Results.ValidationProblem(errors);
      }

      CategoryDto? categoryDto = await categoryService.CreateCategoryAsync(createCategoryDto);

      // null betyder att en kategori med samma slug redan finns
      if (categoryDto is null)
      {
        errors["name"] = ["A category with this name already exists."];

        return Results.ValidationProblem(errors);
      }

      // 201 Created, med adressen till den nya kategorin i location-headern
      return Results.Created($"/api/categories/{categoryDto.Id}", categoryDto);
    });

    // DELETE /api/categories/{id} - ta bort en kategori, 204 om den raderades, 404 om den inte finns
    app.MapDelete("/api/categories/{id:int}", async (int id, CategoryService categoryService) =>
    {
      // Servicen försöker radera och returnerar false om id:t inte finns
      bool deleted = await categoryService.DeleteCategoryAsync(id);

      if (!deleted)
      {
        return Results.NotFound();
      }

      // 204 betyder att det gick bra men att det inte finns något att skicka tillbaka
      return Results.NoContent();
    });

    // POST /api/categories/{categoryId:int}/products/{productId:int} - lägg till en produkt i en kategori
    // 204 om den lades till, 404 om kategorin eller produkten inte finns
    app.MapPost("/api/categories/{categoryId:int}/products/{productId:int}", async (int categoryId, int productId, CategoryService categoryService) =>
    {
      bool added = await categoryService.AddProductToCategoryAsync(categoryId, productId);

      if (!added)
      {
        return Results.NotFound();
      }

      return Results.NoContent();
    });

    // DELETE /api/categories/{categoryId:int}/products/{productId:int} - ta bort en produkt från en kategori
    // 204 om den togs bort, 404 om kategorin eller produkten inte finns eller om de inte är kopplade
    app.MapDelete("/api/categories/{categoryId:int}/products/{productId:int}", async (int categoryId, int productId, CategoryService categoryService) =>
    {
      bool removed = await categoryService.RemoveProductFromCategoryAsync(categoryId, productId);

      if (!removed)
      {
        return Results.NotFound();
      }

      return Results.NoContent();
    });
    // PATCH /api/categories/{id} - ändra en kategori med ett JSON Patch-dokument
    // 200 med hela den uppdaterade kategorin, 400 om patchen eller värdena är ogiltiga, 404 om kategorin inte finns
    app.MapPatch("/api/categories/{id:int}", async (int id, JsonPatchDocument<UpdateCategoryDto>? patchDocument, CategoryService categoryService) =>
    {
      // En tom eller saknad body ger inget patch-dokument
      if (patchDocument is null)
      {
        Dictionary<string, string[]> bodyErrors = [];
        bodyErrors["patch"] = ["A JSON Patch document is required."];

        return Results.ValidationProblem(bodyErrors);
      }

      // Kategorins ändringsbara fält, null om den inte finns
      UpdateCategoryDto? updateCategoryDto = await categoryService.GetCategoryForUpdateAsync(id);

      if (updateCategoryDto is null)
      {
        return Results.NotFound();
      }

      // Här samlas alla valideringsfel, med fältets namn som nyckel
      Dictionary<string, string[]> errors = [];

      // Kör patch-operationerna på DTO:n. Är en operation felaktig, t.ex. en path som inte finns, hamnar felet i callbacken
      List<string> patchErrors = [];

      patchDocument.ApplyTo(updateCategoryDto, jsonPatchError => patchErrors.Add(jsonPatchError.ErrorMessage));

      if (patchErrors.Count > 0)
      {
        errors["patch"] = patchErrors.ToArray();

        return Results.ValidationProblem(errors);
      }

      // Validera de patchade värdena med samma regler som POST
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

      // Finns det några fel svarar vi 400 och skickar med felen (ProblemDetails)
      if (errors.Count > 0)
      {
        return Results.ValidationProblem(errors);
      }

      CategoryDto? categoryDto = await categoryService.UpdateCategoryAsync(id, updateCategoryDto);

      // null betyder att en annan kategori redan har den slug som det nya namnet ger
      if (categoryDto is null)
      {
        errors["name"] = ["A category with this name already exists."];

        return Results.ValidationProblem(errors);
      }

      // 200 OK med hela kategorin, eftersom sluggen kan ändras när namnet ändras
      return Results.Ok(categoryDto);
    })
    .Accepts<JsonPatchDocument<UpdateCategoryDto>>("application/json-patch+json", "application/json");
  }
}

