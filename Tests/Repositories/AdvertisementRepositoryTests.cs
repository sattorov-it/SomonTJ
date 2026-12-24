using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Tests.Repositories;

public class AdvertisementRepositoryTests
{
    private static ApplicationDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task AddAdvertisement_NewAdvertisement_IsSaved()
    {
        using var context = CreateInMemoryContext();
        var repository = new AdvertisementRepository(context);

        var result = await repository.AddAdvertisementAsync(new Advertisements { Id = 1, Title = "Phone" });

        Assert.True(result);
        Assert.Equal(1, await context.Advertisements.CountAsync());
    }

    [Fact]
    public async Task DeleteAdvertisement_ExistingId_RemovesIt()
    {
        using var context = CreateInMemoryContext();
        var repository = new AdvertisementRepository(context);
        await repository.AddAdvertisementAsync(new Advertisements { Id = 1, Title = "Phone" });

        var result = await repository.DeleteAdvertisementAsync(1);

        Assert.True(result);
        Assert.Equal(0, await context.Advertisements.CountAsync());
    }

    [Fact]
    public async Task DeleteAdvertisement_MissingId_ReturnsFalse()
    {
        using var context = CreateInMemoryContext();
        var repository = new AdvertisementRepository(context);

        var result = await repository.DeleteAdvertisementAsync(99);

        Assert.False(result);
    }
}
