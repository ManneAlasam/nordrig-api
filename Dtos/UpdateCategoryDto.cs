namespace NordRig.Dtos;

// The fields of a category that can be changed with PATCH. Not the id, not the slug
// and not the products (they are changed with the add/remove product routes).
// It is a class with get/set (not record) so JSON Patch can change the values.
// No "required" here: a missing or null value should give our own validation error.
public class UpdateCategoryDto
{
  public string? Name { get; set; }
  public string? Image { get; set; }
}
