using Microsoft.EntityFrameworkCore;
using BookAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Enable static files (ảnh)
app.UseStaticFiles();

app.MapControllers();

// 🔥 PORT 9999
app.Run("http://localhost:9999");