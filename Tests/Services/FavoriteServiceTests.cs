using System.Net;
using Application.DTOs;
using Application.Services;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Moq;

namespace Tests.Services;

public class FavoriteServiceTests
{
    [Fact]
    public async Task AddFavorite_RepositoryReturnsTrue_ReturnsOk()
    {
        var mockRepo = new Mock<IFavoriteRepository>();
        mockRepo.Setup(r => r.AddFavoriteAsync(It.IsAny<Favorites>())).ReturnsAsync(true);
        var service = new FavoriteService(mockRepo.Object);

        var result = await service.AddFavoriteAsync(new CreateFavoriteDto { UserId = 1, AdvertisementId = 1 });

        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
    }

    [Fact]
    public async Task DeleteFavorite_MissingId_ReturnsNotFound()
    {
        var mockRepo = new Mock<IFavoriteRepository>();
        mockRepo.Setup(r => r.DeleteFavoriteAsync(99)).ReturnsAsync(false);
        var service = new FavoriteService(mockRepo.Object);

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
        var service = new FavoriteService(mockRepo.Object);

        var result = await service.GetFavoritesAsync(new FavoriteFilter { PageSize = pageSize });

        Assert.Equal(expected, result.PageSize);
    }
}
