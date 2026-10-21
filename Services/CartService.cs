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
}
