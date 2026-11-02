using NordRig.Dtos;
using NordRig.Services;

namespace NordRig.Endpoints;

// Innehåller alla varukorgsrutter
public static class CartEndpoints
{
  // Gör så att vi kan skriva app.MapCartEndpoints() i Program.cs (extension method)
  public static void MapCartEndpoints(this WebApplication app)
  {
    // POST /api/carts - skapar en tom varukorg, returnerar 201 Created med varukorgen
    app.MapPost("/api/carts", async (CartService cartService) =>
    {
      CartDto cartDto = await cartService.CreateCartAsync();

      // 201 Created med en location-header som pekar på den nya varukorgen
      return Results.Created($"/api/carts/{cartDto.Id}", cartDto);
    });

    // GET /api/carts/{id:int} - returnerar en varukorg med dess rader, 404 om id:t inte finns
    app.MapGet("/api/carts/{id:int}", async (int id, CartService cartService) =>
    {
      // Servicen returnerar null när varukorgen inte finns
      CartDto? cartDto = await cartService.GetCartByIdAsync(id);

      if (cartDto is null)
      {
        return Results.NotFound();
      }

      return Results.Ok(cartDto);
    });

    // POST /api/carts/{id:int}/items - lägger till en produkt i en varukorg, ökar antalet om produkten redan finns
    app.MapPost("/api/carts/{id:int}/items", async (int id, AddCartItemDto addCartItemDto, CartService cartService) =>
    {
      // Antalet måste vara mellan 1 och 99
      if (addCartItemDto.Quantity < 1 || addCartItemDto.Quantity > 99)
      {
        Dictionary<string, string[]> errors = [];
        errors["quantity"] = ["Quantity must be between 1 and 99."];

        return Results.ValidationProblem(errors);
      }

      AddCartItemResult result = await cartService.AddItemToCartAsync(id, addCartItemDto);

      // Välj rätt svar beroende på vad servicen svarade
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

      // Produkten lades till, skicka tillbaka den uppdaterade varukorgen
      CartDto? cartDto = await cartService.GetCartByIdAsync(id);

      return Results.Ok(cartDto);
    });

    // PUT /api/carts/{id:int}/items/{productId:int} - sätter ett nytt antal på en rad i varukorgen
    app.MapPut("/api/carts/{id:int}/items/{productId:int}", async (int id, int productId, UpdateCartItemDto updateCartItemDto, CartService cartService) =>
    {
      // Antalet måste vara mellan 1 och 99
      if (updateCartItemDto.Quantity < 1 || updateCartItemDto.Quantity > 99)
      {
        Dictionary<string, string[]> errors = [];
        errors["quantity"] = ["Quantity must be between 1 and 99."];

        return Results.ValidationProblem(errors);
      }

      UpdateCartItemResult result = await cartService.UpdateCartItemAsync(id, productId, updateCartItemDto);

      // Saknas varukorgen eller raden blir det 404
      if (result == UpdateCartItemResult.CartNotFound || result == UpdateCartItemResult.ItemNotFound)
      {
        return Results.NotFound();
      }

      // Antalet ändrades, skicka tillbaka den uppdaterade varukorgen
      CartDto? cartDto = await cartService.GetCartByIdAsync(id);

      return Results.Ok(cartDto);
    });

    // DELETE /api/carts/{id:int}/items/{productId:int} - tar bort en rad från en varukorg, 204 vid lyckat resultat
    app.MapDelete("/api/carts/{id:int}/items/{productId:int}", async (int id, int productId, CartService cartService) =>
    {
      RemoveCartItemResult result = await cartService.RemoveCartItemAsync(id, productId);

      // Saknas varukorgen eller raden blir det 404
      if (result == RemoveCartItemResult.CartNotFound || result == RemoveCartItemResult.ItemNotFound)
      {
        return Results.NotFound();
      }

      // Raden togs bort. 204 No Content eftersom det inte finns något att skicka tillbaka
      return Results.NoContent();
    });

    // DELETE /api/carts/{id:int} - raderar en hel varukorg med alla dess rader, 204 vid lyckat resultat, 404 om den inte finns
    app.MapDelete("/api/carts/{id:int}", async (int id, CartService cartService) =>
    {
      bool deleted = await cartService.DeleteCartAsync(id);

      if (!deleted)
      {
        return Results.NotFound();
      }

      // Varukorgen raderades. 204 No Content eftersom det inte finns något att skicka tillbaka
      return Results.NoContent();
    });
  }
}
