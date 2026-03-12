using Hackerrank_Product_Manager.Data;
using Hackerrank_Product_Manager.Service;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.InMemory;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ProductContext>(options =>
    options.UseInMemoryDatabase("productdb"));

builder.Services.AddScoped<IProductCollectionService, ProductCollectionService>();
// Add services to the container.

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ProductContext>();
    ProductSeed.SeedProducts(context);
}

app.Run();
