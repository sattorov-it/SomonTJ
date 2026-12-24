using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Tests.Repositories;

public class CategoryRepositoryTests
{
    private static ApplicationDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task AddCategory_NewCategory_IsSaved()
    {
        using var context = CreateInMemoryContext();
        var repository = new CategoryRepository(context);

        var result = await repository.AddCategoryAsync(new Categories { Id = 1, Name = "Cars" });

        Assert.True(result);
        Assert.Equal(1, await context.Categories.CountAsync());
    }

    [Fact]
    public async Task DeleteCategory_ExistingId_RemovesIt()
    {
        using var context = CreateInMemoryContext();
        var repository = new CategoryRepository(context);
        await repository.AddCategoryAsync(new Categories { Id = 1, Name = "Cars" });

        var result = await repository.DeleteCategoryAsync(1);

        Assert.True(result);
        Assert.Equal(0, await context.Categories.CountAsync());
    }

    [Fact]
    public async Task DeleteCategory_MissingId_ReturnsFalse()
    {
        using var context = CreateInMemoryContext();
        var repository = new CategoryRepository(context);

        var result = await repository.DeleteCategoryAsync(99);

        Assert.False(result);
    }
}
