using Microsoft.EntityFrameworkCore;
using NordRig.Data;
using NordRig.Dtos;
using NordRig.Models;

namespace NordRig.Services;

// Contains the logic for products so the endpoints stay thin
public class ProductService(ApplicationDbContext context)
{
  // Returns one page of products from the database as DTOs
  public async Task<List<ProductDto>> GetAllProductsAsync(int page, int pageSize)
  {
    // OrderBy is needed so the pages always come in the same order
    // Skip jumps over the products on earlier pages. Take picks the products for this page
    List<Product> products = await context.Products
      .OrderBy(product => product.Id)
      .Skip((page - 1) * pageSize)
      .Take(pageSize)
      .ToListAsync();

    List<ProductDto> productDtos = [];

    // Map each entity to a DTO so the entity is never exposed to the client.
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

  // Creates a product and returns as a DTO
  // Returns null if a product with the same slug already exists
  public async Task<ProductDto?> CreateProductAsync(CreateProductDto createProductDto)
  {
    // Generate the slug from the name. Name is validated in the endpoint before this runs.
    string slug = SlugHelper.CreateSlug(createProductDto.Name!);

    // The slug must be unique. Check if one already exists
    bool slugExists = await context.Products.AnyAsync(product => product.UrlSlug == slug);

    if (slugExists)
    {
      return null;
    }

    Product product = new Product
    {
      Name = createProductDto.Name!,
      Description = createProductDto.Description!,
      Price = createProductDto.Price,
      Image = createProductDto.Image!,
      UrlSlug = slug
    };

    // Add the new product and save it to the database
    context.Products.Add(product);
    await context.SaveChangesAsync();

    // The Database has now created the id and can be returned.
    ProductDto productDto = new ProductDto(
      product.Id,
      product.Name,
      product.Description,
      product.Price,
      product.Image,
      product.UrlSlug);

    return productDto;
  }

  // Deletes a product by id, returns false if it does not exist
  public async Task<bool> DeleteProductAsync(int id)
  {
    // Look up the product entity (we need the entity itself not the DTO)
    Product? product = await context.Products.FirstOrDefaultAsync(p => p.Id == id);

    // Nothing to delete
    if (product is null)
    {
      return false;
    }

    // Mark the entity for removal and write it to the database
    context.Products.Remove(product);
    await context.SaveChangesAsync();

    return true;
  }


  // Returns the changeable fields of a product for PATCH or null if the product does not exist.
  public async Task<UpdateProductDto?> GetProductForUpdateAsync(int id)
  {
    Product? product = await context.Products.FirstOrDefaultAsync(product => product.Id == id);

    if (product is null)
    {
      return null;
    }

    // Copy only the fields a client is allowed to change (not id, not slug)
    UpdateProductDto updateProductDto = new UpdateProductDto
    {
      Name = product.Name,
      Description = product.Description,
      Price = product.Price,
      Image = product.Image
    };

    return updateProductDto;
  }

  // Saves the patched values and returns the updated product as a DTO
  // Returns null if the product does not exist or if the new name gives a slug another product already has
  public async Task<ProductDto?> UpdateProductAsync(int id, UpdateProductDto updateProductDto)
  {
    // We need the entity itself to change it
    Product? product = await context.Products.FirstOrDefaultAsync(product => product.Id == id);

    if (product is null)
    {
      return null;
    }

    // The slug follows the name. The values are validated in the endpoint before this runs.
    string slug = SlugHelper.CreateSlug(updateProductDto.Name!);

    // Another product (not this one) must not already use the slug
    bool slugTaken = await context.Products.AnyAsync(other => other.UrlSlug == slug && other.Id != id);

    if (slugTaken)
    {
      return null;
    }

    product.Name = updateProductDto.Name!;
    product.Description = updateProductDto.Description!;
    product.Price = updateProductDto.Price;
    product.Image = updateProductDto.Image!;
    product.UrlSlug = slug;

    // EF notices that the tracked entity changed and writes an UPDATE
    await context.SaveChangesAsync();

    ProductDto productDto = new ProductDto(
      product.Id,
      product.Name,
      product.Description,
      product.Price,
      product.Image,
      product.UrlSlug);

    return productDto;

  }
}
