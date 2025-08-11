using Microsoft.EntityFrameworkCore;
using WMS.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<WMSContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<WMSContext>();
        context.Database.Migrate(); // Применяем все ожидающие миграции

        // Seed Data
        if (!context.Resources.Any())
        {
            context.Resources.AddRange(
                new WMS.Models.Resource { Name = "Шуруп" },
                new WMS.Models.Resource { Name = "Гайка" }
            );
        }

        if (!context.UnitOfMeasures.Any())
        {
            context.UnitOfMeasures.AddRange(
                new WMS.Models.UnitOfMeasure { Name = "Штука" },
                new WMS.Models.UnitOfMeasure { Name = "Килограмм" }
            );
        }

        context.SaveChanges();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating or seeding the database.");
    }
}

app.Run();
