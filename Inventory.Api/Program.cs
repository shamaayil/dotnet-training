using Inventory.Infrastructure;
using Inventory.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<InventoryDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("Inventory.Infrastructure") 
    ));

builder.Services.AddSingleton<IInventoryService, InventoryService>();

var app = builder.Build();

app.MapControllers();

app.Run();
