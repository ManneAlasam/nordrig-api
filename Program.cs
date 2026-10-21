using Microsoft.EntityFrameworkCore;
using NordRig.Data;
using NordRig.Endpoints;
using NordRig.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddDbContext<ApplicationDbContext>(options =>
  options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register the service so it can be injected into the endpoints
builder.Services.AddScoped<ProductService>();

// Register the service so it can be injected into the endpoints
builder.Services.AddScoped<CategoryService>();

builder.Services.AddScoped<CartService>();

// Generate an OpenAPI description of all endpoints
builder.Services.AddOpenApi();

var app = builder.Build();

// Register all product routes
app.MapProductEndpoints();

// Register all category routes
app.MapCategoryEndpoints();

// Register all cart routes
app.MapCartEndpoints();

// Serve the OpenAPI description (/openapi/v1.json) and the Scalar UI (/scalar)
app.MapOpenApi();
app.MapScalarApiReference();

app.Run();


