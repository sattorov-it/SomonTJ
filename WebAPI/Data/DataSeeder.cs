using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        if (!await db.Cities.AnyAsync())
        {
            string[] cities = { "Душанбе", "Худжанд", "Бохтар", "Куляб" };
            db.Cities.AddRange(cities.Select(name => new Cities { Name = name }));
        }

        if (!await db.Categories.AnyAsync())
        {
            string[] categories = { "Транспорт", "Недвижимость", "Электроника", "Услуги" };
            db.Categories.AddRange(categories.Select(name => new Categories { Name = name }));
        }

        await db.SaveChangesAsync();
    }
}
