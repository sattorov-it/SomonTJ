using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Tests.Repositories;

public class FavoriteRepositoryTests
{
    private static ApplicationDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task AddFavorite_NewFavorite_IsSaved()
    {
        using var context = CreateInMemoryContext();
        var repository = new FavoriteRepository(context);

        var result = await repository.AddFavoriteAsync(new Favorites { Id = 1, UserId = 1, AdvertisementId = 1 });

        Assert.True(result);
        Assert.Equal(1, await context.Favorites.CountAsync());
    }

    [Fact]
    public async Task DeleteFavorite_ExistingId_RemovesIt()
    {
        using var context = CreateInMemoryContext();
        var repository = new FavoriteRepository(context);
        await repository.AddFavoriteAsync(new Favorites { Id = 1, UserId = 1, AdvertisementId = 1 });

        var result = await repository.DeleteFavoriteAsync(1);

        Assert.True(result);
        Assert.Equal(0, await context.Favorites.CountAsync());
    }

    [Fact]
    public async Task DeleteFavorite_MissingId_ReturnsFalse()
    {
        using var context = CreateInMemoryContext();
        var repository = new FavoriteRepository(context);

        var result = await repository.DeleteFavoriteAsync(99);

        Assert.False(result);
    }
}
