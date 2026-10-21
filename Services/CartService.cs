using Microsoft.EntityFrameworkCore;
using NordRig.Data;
using NordRig.Dtos;
using NordRig.Models;

namespace NordRig.Services;

// Contains the logic for carts so the endpoint stay thin
public class CartService(ApplicationDbContext context)
{

  // Creates an empty cart and returns it as DTO
  public async Task<CartDto> CreateCartAsync()
  {
    Cart cart = new Cart();

    context.Carts.Add(cart);
    await context.SaveChangesAsync();

    // A new cart has no rows yet so the total is 0
    CartDto cartDto = new CartDto(cart.Id, [], 0);

    return cartDto;
  }

  // Include loads the rows ThenInclude loads the product of each row.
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

    // Map each row to a DTO and add upp the total price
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

  // Adds a product to a cart. If the product is already there the quantity is increased
  public async Task<AddCartItemResult> AddItemToCartAsync(int cartId, AddCartItemDto addCartItemDto)
  {
    // Load the cart with its rows so we can see if the product is already in it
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

    // Look for an existing row for this product in the cart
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
      // The product is already in the cart: the total quantity must stay at 99 or less
      if (existingCartItem.Quantity + addCartItemDto.Quantity > 99)
      {
        return AddCartItemResult.QuantityTooHigh;
      }

      existingCartItem.Quantity += addCartItemDto.Quantity;
    }

    await context.SaveChangesAsync();

    return AddCartItemResult.Added;
  }

  // Sets a new quantity on a row that is already in the cart
  public async Task<UpdateCartItemResult> UpdateCartItemAsync(int cartId, int productId, UpdateCartItemDto updateCartItemDto)
  {
    // Load the cart with its rows so we can find the right row
    Cart? cart = await context.Carts
      .Include(cart => cart.Items)
      .FirstOrDefaultAsync(cart => cart.Id == cartId);

    if (cart is null)
    {
      return UpdateCartItemResult.CartNotFound;
    }

    // Look for the row of this product in the cart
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

  // Removes the row of one product from a cart
  public async Task<RemoveCartItemResult> RemoveCartItemAsync(int cartId, int productId)
  {
    // Load the cart with its rows so we can find the right row
    Cart? cart = await context.Carts
      .Include(cart => cart.Items)
      .FirstOrDefaultAsync(cart => cart.Id == cartId);

    if (cart is null)
    {
      return RemoveCartItemResult.CartNotFound;
    }

    // Look for the row of this product in the cart
    CartItem? cartItem = cart.Items
      .FirstOrDefault(cartItem => cartItem.ProductId == productId);

    if (cartItem is null)
    {
      return RemoveCartItemResult.ItemNotFound;
    }

    // Remove the row from the CartItems table, the product itself is not touched
    context.CartItems.Remove(cartItem);
    await context.SaveChangesAsync();

    return RemoveCartItemResult.Removed;
  }

  // Deletes a whole cart, returns false if the cart does not exist
  public async Task<bool> DeleteCartAsync(int id)
  {
    Cart? cart = await context.Carts.FirstOrDefaultAsync(cart => cart.Id == id);

    if (cart is null)
    {
      return false;
    }

    // The rows of the cart are deleted automatically (cascade delete)
    context.Carts.Remove(cart);
    await context.SaveChangesAsync();

    return true;
  }
}
