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
    app.MapGet("/api/products", async (ProductService productService) =>
    {
      List<ProductDto> productDtos = await productService.GetAllProductsAsync();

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
