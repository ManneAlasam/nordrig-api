using NordRig.Dtos;
using NordRig.Services;

namespace NordRig.Endpoints;

// Holds all cart routes
public static class CartEndpoints
{
  // Extension method so Program.cs can call app.MapCartEndpoints()
  public static void MapCartEndpoints(this WebApplication app)
  {
    // POST /api/carts - creates an empty cart, returns 201 Created with the cart
    app.MapPost("/api/carts", async (CartService cartService) =>
    {
      CartDto cartDto = await cartService.CreateCartAsync();

      // 201 Created with a location header that points to the new cart
      return Results.Created($"/api/carts/{cartDto.Id}", cartDto);
    });

    // GET /api/carts/{id:int} - returns one cart with its rows, 404 if the id does not exist
    app.MapGet("/api/carts/{id:int}", async (int id, CartService cartService) =>
    {
      // The service returns null when the cart does not exist
      CartDto? cartDto = await cartService.GetCartByIdAsync(id);

      if (cartDto is null)
      {
        return Results.NotFound();
      }

      return Results.Ok(cartDto);
    });
  }
}
