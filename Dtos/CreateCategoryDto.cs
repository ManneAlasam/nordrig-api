namespace NordRig.Dtos;

// What the client sends when creating a category
// No id (the database creates it) and no slug (the backend generates it from the name)
// No "required" here: a missing value should give our own validation error
public record CreateCategoryDto(
  string? Name,
  string? Image);
