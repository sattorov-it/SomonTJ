using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Tests.Repositories;

public class UserRepositoryTests
{
    private static ApplicationDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task AddUser_NewUser_IsSaved()
    {
        using var context = CreateInMemoryContext();
        var repository = new UserRepository(context);

        var result = await repository.AddUserAsync(new Users { Id = 1, FullName = "Ali", Email = "ali@mail.tj", Phone = "900000000", Password = "123456" });

        Assert.True(result);
        Assert.Equal(1, await context.Users.CountAsync());
    }

    [Fact]
    public async Task DeleteUser_ExistingId_RemovesIt()
    {
        using var context = CreateInMemoryContext();
        var repository = new UserRepository(context);
        await repository.AddUserAsync(new Users { Id = 1, FullName = "Ali", Email = "ali@mail.tj", Phone = "900000000", Password = "123456" });

        var result = await repository.DeleteUserAsync(1);

        Assert.True(result);
        Assert.Equal(0, await context.Users.CountAsync());
    }

    [Fact]
    public async Task DeleteUser_MissingId_ReturnsFalse()
    {
        using var context = CreateInMemoryContext();
        var repository = new UserRepository(context);

        var result = await repository.DeleteUserAsync(99);

        Assert.False(result);
    }
}
