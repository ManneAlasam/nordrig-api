using Microsoft.EntityFrameworkCore;
using NordRig.Data;
using NordRig.Endpoints;
using NordRig.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Lägg till tjänster i containern
builder.Services.AddDbContext<ApplicationDbContext>(options =>
  options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registrera tjänsten så att den kan injiceras i endpointsen
builder.Services.AddScoped<ProductService>();

// Registrera tjänsten så att den kan injiceras i endpointsen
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

// Servera OpenAPI-beskrivningen (/openapi/v1.json) och Scalar-gränssnittet (/scalar)
app.MapOpenApi();
app.MapScalarApiReference();

app.Run();


