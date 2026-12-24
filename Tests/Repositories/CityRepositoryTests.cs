using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Tests.Repositories;

public class CityRepositoryTests
{
    private static ApplicationDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task AddCity_NewCity_IsSaved()
    {
        using var context = CreateInMemoryContext();
        var repository = new CityRepository(context);

        var result = await repository.AddCityAsync(new Cities { Id = 1, Name = "Dushanbe" });

        Assert.True(result);
        Assert.Equal(1, await context.Cities.CountAsync());
    }

    [Fact]
    public async Task DeleteCity_ExistingId_RemovesIt()
    {
        using var context = CreateInMemoryContext();
        var repository = new CityRepository(context);
        await repository.AddCityAsync(new Cities { Id = 1, Name = "Dushanbe" });

        var result = await repository.DeleteCityAsync(1);

        Assert.True(result);
        Assert.Equal(0, await context.Cities.CountAsync());
    }

    [Fact]
    public async Task DeleteCity_MissingId_ReturnsFalse()
    {
        using var context = CreateInMemoryContext();
        var repository = new CityRepository(context);

        var result = await repository.DeleteCityAsync(99);

        Assert.False(result);
    }
}
