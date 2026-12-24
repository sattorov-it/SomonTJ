using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Services;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Moq;

namespace Tests.Services;

public class FavoriteServiceTests
{
    private static ICurrentUserService CurrentUser(bool isStaff = true, int? userId = 1)
    {
        var mock = new Mock<ICurrentUserService>();
        mock.Setup(c => c.IsStaff).Returns(isStaff);
        mock.Setup(c => c.GetUserIdAsync()).ReturnsAsync(userId);
        return mock.Object;
    }

    [Fact]
    public async Task AddFavorite_RepositoryReturnsTrue_ReturnsOk()
    {
        var mockRepo = new Mock<IFavoriteRepository>();
        mockRepo.Setup(r => r.AddFavoriteAsync(It.IsAny<Favorites>())).ReturnsAsync(true);
        var service = new FavoriteService(mockRepo.Object, CurrentUser());

        var result = await service.AddFavoriteAsync(new CreateFavoriteDto { UserId = 1, AdvertisementId = 1 });

        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
    }

    [Fact]
    public async Task DeleteFavorite_MissingId_ReturnsNotFound()
    {
        var mockRepo = new Mock<IFavoriteRepository>();
        mockRepo.Setup(r => r.DeleteFavoriteAsync(99)).ReturnsAsync(false);
        var service = new FavoriteService(mockRepo.Object, CurrentUser());

        var result = await service.DeleteFavoriteAsync(99);

        Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(20, 20)]
    [InlineData(500, 100)]
    public async Task GetFavorites_PageSizeOutOfRange_IsClamped(int pageSize, int expected)
    {
        var mockRepo = new Mock<IFavoriteRepository>();
        mockRepo.Setup(r => r.GetFavoritesAsync(It.IsAny<FavoriteFilter>()))
            .ReturnsAsync((new List<Favorites>(), 0));
        var service = new FavoriteService(mockRepo.Object, CurrentUser());

        var result = await service.GetFavoritesAsync(new FavoriteFilter { PageSize = pageSize });

        Assert.Equal(expected, result.PageSize);
    }

    [Fact]
    public async Task DeleteFavorite_NotOwner_ReturnsForbidden()
    {
        var mockRepo = new Mock<IFavoriteRepository>();
        mockRepo.Setup(r => r.GetFavoriteAsync(1)).ReturnsAsync(new Favorites { Id = 1, UserId = 2 });
        var service = new FavoriteService(mockRepo.Object, CurrentUser(false));

        var result = await service.DeleteFavoriteAsync(1);

        Assert.Equal(HttpStatusCode.Forbidden, result.StatusCode);
    }
}
