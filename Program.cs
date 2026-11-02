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
builder.Services.AddOpenApi();

var app = builder.Build();

// Registrera alla produktrutter
app.MapProductEndpoints();

// Registrera alla kategorirutter
app.MapCategoryEndpoints();

// Registrera alla varukorgsrutter
app.MapCartEndpoints();

// Gör OpenAPI-dokumentation (/openapi/v1.json) och Scalar (/scalar) tillgängliga
app.MapOpenApi();
app.MapScalarApiReference();

app.Run();

