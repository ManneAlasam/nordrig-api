using NordRig.Dtos;
using NordRig.Services;

namespace NordRig.Endpoints;

// Groups all product routes so Program.cs stays small
public static class ProductEndpoints
{
  // Extension method that registers the product routes on the app
  public static void MapProductEndpoints(this WebApplication app)
  {
    // GET /api/products return all products
    // GET /api/products?slug=... returns a list with 0 or 1 products that match the slug.
    app.MapGet("/api/products", async (string? slug, ProductService productService) =>
    {
      // No slug in the query string: return all products
      if (string.IsNullOrWhiteSpace(slug))
      {
        List<ProductDto> allProductDtos = await productService.GetAllProductsAsync();

        return Results.Ok(allProductDtos);
      }

      // Always 200 OK, the list is empty if no product has that slug.

      List<ProductDto> productDtos = await productService.GetProductsBySlugAsync(slug);

      return Results.Ok(productDtos);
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

    
  }
}
