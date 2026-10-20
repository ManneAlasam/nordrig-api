namespace NordRig.Dtos;

// The fields of a product that can be changed with PATCH. Not the id, and not the slug (it follows the name).
// It is a class with get/set (not a record) so JSON Patch can change the values.
// No "required" here: a missing or null value should give our own validation error
public class UpdateProductDto
{
  public string? Name { get; set; }

  public string? Description { get; set; }

  public decimal Price { get; set; }

  public string? Image { get; set; }
}
