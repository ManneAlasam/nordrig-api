using System.Text.RegularExpressions;

namespace NordRig.Services;

// Creates URL-friendly slugs e.g. "Crucial M2 Hårddisk" becomes "crucial-m2-harddisk"
public static class SlugHelper
{
  public static string CreateSlug(string name)
  {
    // Lowecase and remove spaces at the start and end
    string slug = name.Trim().ToLower();

    // Swedish letters become plain letters
    slug = slug.Replace("å", "a").Replace("ä", "a").Replace("ö", "o");

    // Remove everything except letters, digits, spaces and hyphens
    slug = Regex.Replace(slug, "[^a-z0-9 -]", "");

    // Spaces becomes hyphens
    slug = slug.Replace(" ", "-");

    return slug;
  }
}
