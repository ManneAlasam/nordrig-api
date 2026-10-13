using Microsoft.EntityFrameworkCore;
using NordRig.Data;
using NordRig.Dtos;
using NordRig.Models;

namespace NordRig.Services;

// Contains the logic for products so the endpoints stay thin
public class ProductService(ApplicationDbContext context)
{
  // Returns all products from the database as DTOs
  public async Task<List<ProductDto>> GetAllProductsAsync()
  {
    // Fetch all rows from the Products Table as Product entities
    List<Product> products = await context.Products.ToListAsync();

    List<ProductDto> productDtos = [];

    // Map each entity to a DTO so the entity is never exposed to the client
    foreach (Product product in products)
    {
      ProductDto productDto = new ProductDto(
        product.Id,
        product.Name,
        product.Description,
        product.Price,
        product.Image,
        product.UrlSlug);

      productDtos.Add(productDto);
    }
    return productDtos;
  }
}
