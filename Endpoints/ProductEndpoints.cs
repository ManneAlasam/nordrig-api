using NordRig.Dtos;
using NordRig.Services;

namespace NordRig.Endpoints;

// Groups all product routes so Program.cs stays small
public static class ProductEndpoints
{
  // Extension method that registers the product routes on the app
  public static void MapProductEndpoints(this WebApplication app)
  {
    // GET /api/products?page=1&pageSize=10 returns one page of products
    // GET /api/products?slug=... returns a list with 0 or 1 products that match the slug.
    app.MapGet("/api/products", async (string? slug, ProductService productService, int page = 1, int pageSize = 10) =>
    {
      // A slug in the query string: always 200 OK, the list is empty if no product has that slug.
      if (!string.IsNullOrWhiteSpace(slug))
      {
        List<ProductDto> productDtos = await productService.GetProductsBySlugAsync(slug);

        return Results.Ok(productDtos);
      }

      // Collects validation errors for the paging values. Key = parameter name.
      Dictionary<string, string[]> errors = [];

      if (page < 1)
      {
        errors["page"] = ["Page must be 1 or greater."];
      }

      if (pageSize < 1 || pageSize > 100)
      {
        errors["pageSize"] = ["PageSize must be between 1 and 100."];
      }

      // Any errors: respond 400 with ProblemDetails and the errors
      if (errors.Count > 0)
      {
        return Results.ValidationProblem(errors);
      }

      List<ProductDto> allProductDtos = await productService.GetAllProductsAsync(page, pageSize);

      return Results.Ok(allProductDtos);
    });

    // GET /api/products/{id} returns one product, or 404 if it does not exist
    app.MapGet("/api/products/{id:int}", async (int id, ProductService productService) =>
    {
      ProductDto? productDto = await productService.GetProductByIdAsync(id);

      if (productDto == null)
      {
        return Results.NotFound();
      }

      return Results.Ok(productDto);
    });

    // POST /api/products creates a product.
    // 201 Created with the new product, or 400 with validation errors.
    app.MapPost("/api/products", async (CreateProductDto createProductDto, ProductService productService) =>
    {
      // Collects all validation errors. Key = field name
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

      // Any errors so far: respond 400 with ProblemDetails and the errors
      if (errors.Count > 0)
      {
        return Results.ValidationProblem(errors);
      }

      ProductDto? productDto = await productService.CreateProductAsync(createProductDto);

      // null means a product with the same slug already exists
      if (productDto == null)
      {
        errors["name"] = ["A product with this name already exists."];

        return Results.ValidationProblem(errors);
      }

      // 201 Created, with the address of the new product in the location header
      return Results.Created($"/api/products/{productDto.Id}", productDto);
    });

    // DELETE /api/products/{id} - remove a product, 204 if deleted, 404 if it does not exist.
    app.MapDelete("/api/products/{id:int}", async (int id, ProductService productService) =>
    {
      // Ask the service to delete, it returns false when the id does not exist
      bool deleted = await productService.DeleteProductAsync(id);

      if (!deleted)
      {
        return Results.NotFound();
      }

      // 204 = success, nothing to send back.
      return Results.NoContent();
    });
  }
}
