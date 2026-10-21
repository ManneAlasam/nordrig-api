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

    // POST /api/carts/{id:int}/items - adds a product to a cart, increase the quantity if product exist
    app.MapPost("/api/carts/{id:int}/items", async (int id, AddCartItemDto addCartItemDto, CartService cartService) =>
    {
      // The quantity must be between 1 and 99
      if (addCartItemDto.Quantity < 1 || addCartItemDto.Quantity > 99)
      {
        Dictionary<string, string[]> errors = [];
        errors["quantity"] = ["Quantity must be between 1 and 99."];

        return Results.ValidationProblem(errors);
      }

      AddCartItemResult result = await cartService.AddItemToCartAsync(id, addCartItemDto);

      // Turn each outcome from the service into the right response
      if (result == AddCartItemResult.CartNotFound || result == AddCartItemResult.ProductNotFound)
      {
        return Results.NotFound();
      }

      if (result == AddCartItemResult.QuantityTooHigh)
      {
        Dictionary<string, string[]> errors = [];
        errors["quantity"] = ["The total quantity of a product in a cart cannot be more than 99."];

        return Results.ValidationProblem(errors);
      }

      // Added: return the updated cart
      CartDto? cartDto = await cartService.GetCartByIdAsync(id);

      return Results.Ok(cartDto);
    });

    // PUT /api/carts/{id:int}/items/{productId:int} - sets a new quantity on a row in the cart
    app.MapPut("/api/carts/{id:int}/items/{productId:int}", async (int id, int productId, UpdateCartItemDto updateCartItemDto, CartService cartService) =>
    {
      // The quantity must be between 1 and 99
      if (updateCartItemDto.Quantity < 1 || updateCartItemDto.Quantity > 99)
      {
        Dictionary<string, string[]> errors = [];
        errors["quantity"] = ["Quantity must be between 1 and 99."];

        return Results.ValidationProblem(errors);
      }

      UpdateCartItemResult result = await cartService.UpdateCartItemAsync(id, productId, updateCartItemDto);

      // Cart or row missing: 404
      if (result == UpdateCartItemResult.CartNotFound || result == UpdateCartItemResult.ItemNotFound)
      {
        return Results.NotFound();
      }

      // Updated: return the updated cart
      CartDto? cartDto = await cartService.GetCartByIdAsync(id);

      return Results.Ok(cartDto);
    });

    // DELETE /api/carts/{id:int}/items/{productId:int} - removes one row from a cart, 204 on success
    app.MapDelete("/api/carts/{id:int}/items/{productId:int}", async (int id, int productId, CartService cartService) =>
    {
      RemoveCartItemResult result = await cartService.RemoveCartItemAsync(id, productId);

      // Cart or row missing: 404
      if (result == RemoveCartItemResult.CartNotFound || result == RemoveCartItemResult.ItemNotFound)
      {
        return Results.NotFound();
      }

      // Removed: 204 No Content, there is nothing to return
      return Results.NoContent();
    });

    // DELETE /api/carts/{id:int} - deletes a whole cart with all its rows, 204 on success, 404 if it does not exist
    app.MapDelete("/api/carts/{id:int}", async (int id, CartService cartService) =>
    {
      bool deleted = await cartService.DeleteCartAsync(id);

      if (!deleted)
      {
        return Results.NotFound();
      }

      // Deleted: 204 No Content there is nothing to return
      return Results.NoContent();
    });
  }
}
