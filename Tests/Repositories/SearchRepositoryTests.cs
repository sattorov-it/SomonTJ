using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Tests.Repositories;

public class SearchRepositoryTests
{
    private static ApplicationDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task AddSearch_NewSearch_IsSaved()
    {
        using var context = CreateInMemoryContext();
        var repository = new SearchRepository(context);

        var result = await repository.AddSearchAsync(new Search { Id = 1, Query = "phone", UserId = 1 });

        Assert.True(result);
        Assert.Equal(1, await context.Search.CountAsync());
    }

    [Fact]
    public async Task DeleteSearch_ExistingId_RemovesIt()
    {
        using var context = CreateInMemoryContext();
        var repository = new SearchRepository(context);
        await repository.AddSearchAsync(new Search { Id = 1, Query = "phone", UserId = 1 });

        var result = await repository.DeleteSearchAsync(1);

        Assert.True(result);
        Assert.Equal(0, await context.Search.CountAsync());
    }

    [Fact]
    public async Task DeleteSearch_MissingId_ReturnsFalse()
    {
        using var context = CreateInMemoryContext();
        var repository = new SearchRepository(context);

        var result = await repository.DeleteSearchAsync(99);

        Assert.False(result);
    }
}
