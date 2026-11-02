using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using NordRig.Dtos;
using NordRig.Services;

namespace NordRig.Endpoints;

// Alla produktrutter ligger här så att Program.cs hålls liten
public static class ProductEndpoints
{
  // Gör så att vi kan skriva app.MapProductEndpoints() i Program.cs (extension method)
  public static void MapProductEndpoints(this WebApplication app)
  {
    // GET /api/products?page=1&pageSize=10 returnerar en sida med produkter
    // GET /api/products?slug=... returnerar en lista med 0 eller 1 produkter som matchar sluggen
    app.MapGet("/api/products", async (string? slug, ProductService productService, int page = 1, int pageSize = 10) =>
    {
      // Om en slug skickas med svarar vi alltid 200 OK. Listan är tom om ingen produkt har den sluggen
      if (!string.IsNullOrWhiteSpace(slug))
      {
        List<ProductDto> productDtos = await productService.GetProductsBySlugAsync(slug);

        return Results.Ok(productDtos);
      }

      // Här samlas felen för page och pageSize, med parameterns namn som nyckel
      Dictionary<string, string[]> errors = [];

      if (page < 1)
      {
        errors["page"] = ["Page must be 1 or greater."];
      }

      if (pageSize < 1 || pageSize > 100)
      {
        errors["pageSize"] = ["PageSize must be between 1 and 100."];
      }

      // Finns det några fel svarar vi 400 och skickar med felen (ProblemDetails)
      if (errors.Count > 0)
      {
        return Results.ValidationProblem(errors);
      }

      List<ProductDto> allProductDtos = await productService.GetAllProductsAsync(page, pageSize);

      return Results.Ok(allProductDtos);
    });

    // GET /api/products/{id} returnerar en produkt, eller 404 om den inte finns
    app.MapGet("/api/products/{id:int}", async (int id, ProductService productService) =>
    {
      ProductDto? productDto = await productService.GetProductByIdAsync(id);

      if (productDto == null)
      {
        return Results.NotFound();
      }

      return Results.Ok(productDto);
    });

    // POST /api/products skapar en produkt
    // 201 Created med den nya produkten, eller 400 med valideringsfel
    app.MapPost("/api/products", async (CreateProductDto createProductDto, ProductService productService) =>
    {
      // Här samlas alla valideringsfel, med fältets namn som nyckel
      Dictionary<string, string[]> errors = [];

      if (string.IsNullOrWhiteSpace(createProductDto.Name))
      {
        errors["name"] = ["Name is required."];
      }
      else if (createProductDto.Name.Length > 100)
      {
        errors["name"] = ["Name can be at most 100 characters"];
      }
      else if (SlugHelper.CreateSlug(createProductDto.Name) == "")
      {
        errors["name"] = ["Name must contain at least one letter or digit."];
      }

      if (string.IsNullOrWhiteSpace(createProductDto.Description))
      {
        errors["description"] = ["Description is required."];
      }
      else if (createProductDto.Description.Length > 1000)
      {
        errors["description"] = ["Description can be at most 1000 characters"];
      }

      if (createProductDto.Price <= 0)
      {
        errors["price"] = ["Price must be greater than 0."];
      }

      if (string.IsNullOrWhiteSpace(createProductDto.Image))
      {
        errors["image"] = ["Image is required."];
      }
      else if (createProductDto.Image.Length > 200)
      {
        errors["image"] = ["Image can be at most 200 characters."];
      }

      // Finns det några fel så här långt svarar vi 400 och skickar med felen (ProblemDetails)
      if (errors.Count > 0)
      {
        return Results.ValidationProblem(errors);
      }

      ProductDto? productDto = await productService.CreateProductAsync(createProductDto);

      // null betyder att en produkt med samma slug redan finns
      if (productDto == null)
      {
        errors["name"] = ["A product with this name already exists."];

        return Results.ValidationProblem(errors);
      }

      // 201 Created, med adressen till den nya produkten i location-headern
      return Results.Created($"/api/products/{productDto.Id}", productDto);
    });

    // DELETE /api/products/{id} - ta bort en produkt, 204 om den raderades, 404 om den inte finns
    app.MapDelete("/api/products/{id:int}", async (int id, ProductService productService) =>
    {
      // Servicen försöker radera och returnerar false om id:t inte finns
      bool deleted = await productService.DeleteProductAsync(id);

      if (!deleted)
      {
        return Results.NotFound();
      }

      // 204 betyder att det gick bra men att det inte finns något att skicka tillbaka
      return Results.NoContent();
    });

    // PATCH /api/products/{id} - ändra en produkt med ett JSON Patch-dokument
    // 200 med hela den uppdaterade produkten, 400 om patchen eller värdena är ogiltiga, 404 om produkten inte finns
    app.MapPatch("/api/products/{id:int}", async (int id, JsonPatchDocument<UpdateProductDto>? patchDocument, ProductService productService) =>
    {
      // En tom eller saknad body ger inget patch-dokument
      if (patchDocument is null)
      {
        Dictionary<string, string[]> bodyErrors = [];
        bodyErrors["patch"] = ["A JSON Patch document is required."];

        return Results.ValidationProblem(bodyErrors);
      }

      // Produktens ändringsbara fält, null om den inte finns
      UpdateProductDto? updateProductDto = await productService.GetProductForUpdateAsync(id);

      if (updateProductDto is null)
      {
        return Results.NotFound();
      }

      // Här samlas alla valideringsfel, med fältets namn som nyckel
      Dictionary<string, string[]> errors = [];

      // Kör patch-operationerna på DTO:n. Är en operation felaktig, t.ex. en path som inte finns, hamnar felet i callbacken
      List<string> patchErrors = [];

      patchDocument.ApplyTo(updateProductDto, jsonPatchError => patchErrors.Add(jsonPatchError.ErrorMessage));

      if (patchErrors.Count > 0)
      {
        errors["patch"] = patchErrors.ToArray();

        return Results.ValidationProblem(errors);
      }

      if (string.IsNullOrWhiteSpace(updateProductDto.Name))
      {
        errors["name"] = ["Name is required."];
      }
      else if (updateProductDto.Name.Length > 100)
      {
        errors["name"] = ["Name can be at most 100 characters."];
      }
      else if (SlugHelper.CreateSlug(updateProductDto.Name) == "")
      {
        errors["name"] = ["Name must contain at least one letter or digit."];
      }

      if (string.IsNullOrWhiteSpace(updateProductDto.Description))
      {
        errors["description"] = ["Description is required."];
      }
      else if (updateProductDto.Description.Length > 1000)
      {
        errors["description"] = ["Description can be at most 1000 characters."];
      }

      if (updateProductDto.Price <= 0)
      {
        errors["price"] = ["Price must be greater than 0."];
      }

      if (string.IsNullOrWhiteSpace(updateProductDto.Image))
      {
        errors["image"] = ["Image is required."];
      }
      else if (updateProductDto.Image.Length > 200)
      {
        errors["image"] = ["Image can be at most 200 characters."];
      }

      // Finns det några fel svarar vi 400 och skickar med felen (ProblemDetails)
      if (errors.Count > 0)
      {
        return Results.ValidationProblem(errors);
      }

      ProductDto? productDto = await productService.UpdateProductAsync(id, updateProductDto);

      // null betyder att en annan produkt redan har den slug som det nya namnet ger
      if (productDto is null)
      {
        errors["name"] = ["A product with this name already exists."];

        return Results.ValidationProblem(errors);
      }

      // 200 OK med hela produkten, eftersom sluggen kan ändras när namnet ändras
      return Results.Ok(productDto);
    })
    .Accepts<JsonPatchDocument<UpdateProductDto>>("application/json-patch+json", "application/json");
  }


}
