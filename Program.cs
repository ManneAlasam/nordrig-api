using Microsoft.EntityFrameworkCore;
using NordRig.Data;
using NordRig.Endpoints;
using NordRig.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Här registreras de tjänster som appen behöver
builder.Services.AddDbContext<ApplicationDbContext>(options =>
  options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registrera servicen så att endpointsen kan få den via DI
builder.Services.AddScoped<ProductService>();

// Registrera servicen så att endpointsen kan få den via DI
builder.Services.AddScoped<CategoryService>();

builder.Services.AddScoped<CartService>();

// Skapa en OpenAPI-beskrivning av alla endpoints
builder.Services.AddOpenApi(options =>
{
  options.AddDocumentTransformer((document, context, cancellationToken) =>
  {
    document.Info.Title = "NordRig API";
    document.Info.Description = "Produkter för NordRig";
    document.Info.Version = "V1.0";

    return Task.CompletedTask;
  });
});


var app = builder.Build();

// Registrera alla produktrutter
app.MapProductEndpoints();

// Registrera alla kategorirutter
app.MapCategoryEndpoints();

// Registrera alla varukorgsrutter
app.MapCartEndpoints();

// Gör OpenAPI-dokumentation (/openapi/v1.json) och Scalar (/scalar) tillgängliga
app.MapOpenApi();
app.MapScalarApiReference(options =>
{
  options.Title = "NordRig Minimal API";
  options.Theme = ScalarTheme.Laserwave;
  options.Favicon = "/favicon.svg";
  options.Layout = ScalarLayout.Modern;
  options.DarkMode = true;
  options.CustomCss = "@import url('https://fonts.googleapis.com/css2?family=Roboto&display=swap'); * { font-family: 'Roboto', sans-serif !important; }";
  options.Metadata = new Dictionary<string, string>()
  {
    { "ogDescription", "Open Graph description" },
    { "ogTitle", "Open Graph title" },
    { "twitterCard", "summary_large_image" },
    { "twitterSite", "https://example.com/api" },
    { "twitterTitle", "My Api Documentation" },
    { "twitterDescription", "This is the description for the twitter card" },
    { "twitterImage", "https://static.vecteezy.com/system/resources/thumbnails/050/393/628/small/cute-curious-gray-and-white-kitten-in-a-long-shot-photo.jpg" }
  };
});

app.Run();
