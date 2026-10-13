using Microsoft.EntityFrameworkCore;
using NordRig.Data;
using NordRig.Endpoints;
using NordRig.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddDbContext<ApplicationDbContext>(options =>
  options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register the service so it can be injected into the endpoints
builder.Services.AddScoped<ProductService>();

var app = builder.Build();

// Register all product routes
app.MapProductEndpoints();

app.Run();