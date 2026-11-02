using Microsoft.EntityFrameworkCore;
using NordRig.Data;
using NordRig.Dtos;
using NordRig.Models;

namespace NordRig.Services;

// Här ligger logiken för varukorgar så att endpointsen kan hållas korta
public class CartService(ApplicationDbContext context)
{

  // Skapar en tom varukorg och returnerar den som DTO
  public async Task<CartDto> CreateCartAsync()
  {
    Cart cart = new Cart();

    context.Carts.Add(cart);
    await context.SaveChangesAsync();

    // En ny varukorg har inga rader än, så totalen är 0
    CartDto cartDto = new CartDto(cart.Id, [], 0);

    return cartDto;
  }

  // Include hämtar raderna och ThenInclude hämtar produkten till varje rad
  public async Task<CartDto?> GetCartByIdAsync(int id)
  {
    Cart? cart = await context.Carts
      .Include(cart => cart.Items)
      .ThenInclude(cartItem => cartItem.Product)
      .FirstOrDefaultAsync(cart => cart.Id == id);

    if (cart is null)
    {
      return null;
    }

    List<CartItemDto> cartItemDtos = [];
    decimal totalPrice = 0;

    // Gör om varje rad till en DTO och räkna ihop totalpriset
    foreach (CartItem cartItem in cart.Items)
    {
      decimal lineTotal = cartItem.Product.Price * cartItem.Quantity;


      CartItemDto cartItemDto = new CartItemDto(
        cartItem.ProductId,
        cartItem.Product.Name,
        cartItem.Product.Price,
        cartItem.Quantity,
        lineTotal);

      cartItemDtos.Add(cartItemDto);
      totalPrice += lineTotal;
    }

    CartDto cartDto = new CartDto(cart.Id, cartItemDtos, totalPrice);

    return cartDto;
  }

  // Lägger till en produkt i en varukorg. Finns produkten redan ökas antalet
  public async Task<AddCartItemResult> AddItemToCartAsync(int cartId, AddCartItemDto addCartItemDto)
  {
    // Ladda varukorgen med dess rader så vi kan se om produkten redan finns i den
    Cart? cart = await context.Carts
      .Include(cart => cart.Items)
      .FirstOrDefaultAsync(cart => cart.Id == cartId);

    if (cart is null)
    {
      return AddCartItemResult.CartNotFound;
    }

    Product? product = await context.Products
      .FirstOrDefaultAsync(product => product.Id == addCartItemDto.ProductId);

    if (product is null)
    {
      return AddCartItemResult.ProductNotFound;
    }

    // Leta efter en befintlig rad för den här produkten i varukorgen
    CartItem? existingCartItem = cart.Items
      .FirstOrDefault(cartItem => cartItem.ProductId == addCartItemDto.ProductId);

    if (existingCartItem is null)
    {
      CartItem newCartItem = new CartItem
      {
        Product = product,
        Quantity = addCartItemDto.Quantity
      };

      cart.Items.Add(newCartItem);
    }
    else
    {
      // Produkten finns redan i varukorgen, så det nya totala antalet får vara högst 99
      if (existingCartItem.Quantity + addCartItemDto.Quantity > 99)
      {
        return AddCartItemResult.QuantityTooHigh;
      }

      existingCartItem.Quantity += addCartItemDto.Quantity;
    }

    await context.SaveChangesAsync();

    return AddCartItemResult.Added;
  }

  // Sätter ett nytt antal på en rad som redan finns i varukorgen
  public async Task<UpdateCartItemResult> UpdateCartItemAsync(int cartId, int productId, UpdateCartItemDto updateCartItemDto)
  {
    // Ladda varukorgen med dess rader så vi kan hitta rätt rad
    Cart? cart = await context.Carts
      .Include(cart => cart.Items)
      .FirstOrDefaultAsync(cart => cart.Id == cartId);

    if (cart is null)
    {
      return UpdateCartItemResult.CartNotFound;
    }

    // Leta efter produktens rad i varukorgen
    CartItem? cartItem = cart.Items
      .FirstOrDefault(cartItem => cartItem.ProductId == productId);

    if (cartItem is null)
    {
      return UpdateCartItemResult.ItemNotFound;
    }

    cartItem.Quantity = updateCartItemDto.Quantity;

    await context.SaveChangesAsync();

    return UpdateCartItemResult.Updated;
  }

  // Tar bort en produkts rad från en varukorg
  public async Task<RemoveCartItemResult> RemoveCartItemAsync(int cartId, int productId)
  {
    // Ladda varukorgen med dess rader så vi kan hitta rätt rad
    Cart? cart = await context.Carts
      .Include(cart => cart.Items)
      .FirstOrDefaultAsync(cart => cart.Id == cartId);

    if (cart is null)
    {
      return RemoveCartItemResult.CartNotFound;
    }

    // Leta efter produktens rad i varukorgen
    CartItem? cartItem = cart.Items
      .FirstOrDefault(cartItem => cartItem.ProductId == productId);

    if (cartItem is null)
    {
      return RemoveCartItemResult.ItemNotFound;
    }

    // Ta bort raden från tabellen CartItems, själva produkten påverkas inte
    context.CartItems.Remove(cartItem);
    await context.SaveChangesAsync();

    return RemoveCartItemResult.Removed;
  }

  // Raderar en hel varukorg, returnerar false om varukorgen inte finns
  public async Task<bool> DeleteCartAsync(int id)
  {
    Cart? cart = await context.Carts.FirstOrDefaultAsync(cart => cart.Id == id);

    if (cart is null)
    {
      return false;
    }

    // Varukorgens rader raderas automatiskt (cascade delete)
    context.Carts.Remove(cart);
    await context.SaveChangesAsync();

    return true;
  }
}
