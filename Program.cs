using Microsoft.EntityFrameworkCore;
using NordRig.Data;

var builder = WebApplication.CreateBuilder(args);

//Add services to the container
builder.Services.AddDbContext<ApplicationDbContext>(options =>
  options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();