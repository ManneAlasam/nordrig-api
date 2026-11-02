using System.Text.RegularExpressions;

namespace NordRig.Services;

// Skapar URL-vänliga slugs, t.ex. "Crucial M2 Hårddisk" blir "crucial-m2-harddisk"
public static class SlugHelper
{
  public static string CreateSlug(string name)
  {
    // Gör om till små bokstäver och ta bort mellanslag i början och slutet
    string slug = name.Trim().ToLower();

    // Svenska bokstäver blir vanliga bokstäver
    slug = slug.Replace("å", "a").Replace("ä", "a").Replace("ö", "o");

    // Ta bort allt utom bokstäver, siffror, mellanslag och bindestreck
    slug = Regex.Replace(slug, "[^a-z0-9 -]", "");

    // Mellanslag blir bindestreck
    slug = slug.Replace(" ", "-");

    return slug;
  }
}
