using System.Net;
using Application.DTOs;
using Application.Services;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Moq;

namespace Tests.Services;

public class UserServiceTests
{
    [Fact]
    public async Task AddUser_RepositoryReturnsTrue_ReturnsOk()
    {
        var mockRepo = new Mock<IUserRepository>();
        mockRepo.Setup(r => r.AddUserAsync(It.IsAny<Users>())).ReturnsAsync(true);
        var service = new UserService(mockRepo.Object);

        var result = await service.AddUserAsync(new CreateUserDto { FullName = "Ali", Email = "ali@mail.tj", Phone = "900000000" });

        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
    }

    [Fact]
    public async Task DeleteUser_MissingId_ReturnsNotFound()
    {
        var mockRepo = new Mock<IUserRepository>();
        mockRepo.Setup(r => r.DeleteUserAsync(99)).ReturnsAsync(false);
        var service = new UserService(mockRepo.Object);

        var result = await service.DeleteUserAsync(99);

        Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
    }

    [Fact]
    public async Task GetUser_MissingId_ReturnsNotFound()
    {
        var mockRepo = new Mock<IUserRepository>();
        mockRepo.Setup(r => r.GetUserAsync(99)).ReturnsAsync((Users?)null);
        var service = new UserService(mockRepo.Object);

        var result = await service.GetUserAsync(99);

        Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(20, 20)]
    [InlineData(500, 100)]
    public async Task GetUsers_PageSizeOutOfRange_IsClamped(int pageSize, int expected)
    {
        var mockRepo = new Mock<IUserRepository>();
        mockRepo.Setup(r => r.GetUsersAsync(It.IsAny<UserFilter>()))
            .ReturnsAsync((new List<Users>(), 0));
        var service = new UserService(mockRepo.Object);

        var result = await service.GetUsersAsync(new UserFilter { PageSize = pageSize });

        Assert.Equal(expected, result.PageSize);
    }
}
