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

  // Returns one product by id, or null if it does not exist
  public async Task<ProductDto?> GetProductByIdAsync(int id)
  {
    // FirstOrDefaultAsync returns the first match, or null if nothing matches
    Product? product = await context
      .Products
      .FirstOrDefaultAsync(product => product.Id == id);

    if (product == null)
    {
      return null;
    }

    ProductDto productDto = new ProductDto(
      product.Id,
      product.Name,
      product.Description,
      product.Price,
      product.Image,
      product.UrlSlug);

    return productDto;
  }

  // Returns a list with the product that has the given slug (0 or 1 items)
  public async Task<List<ProductDto>> GetProductsBySlugAsync(string slug)
  {
    // The slug is unique so the query returns at most one product
    List<Product> products = await context.Products
      .Where(product => product.UrlSlug == slug)
      .ToListAsync();

    List<ProductDto> productDtos = [];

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
