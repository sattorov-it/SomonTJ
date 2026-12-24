using System.Net;
using Application.DTOs;
using Application.Services;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Moq;
using Microsoft.Extensions.Caching.Memory;

namespace Tests.Services;

public class AdvertisementServiceTests
{
    [Fact]
    public async Task AddAdvertisement_RepositoryReturnsTrue_ReturnsOk()
    {
        var mockRepo = new Mock<IAdvertisementRepository>();
        mockRepo.Setup(r => r.AddAdvertisementAsync(It.IsAny<Advertisements>())).ReturnsAsync(true);
        var service = new AdvertisementService(mockRepo.Object, new MemoryCache(new MemoryCacheOptions()));

        var result = await service.AddAdvertisementAsync(new CreateAdvertisementDto { Title = "Phone" });

        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
    }

    [Fact]
    public async Task DeleteAdvertisement_MissingId_ReturnsNotFound()
    {
        var mockRepo = new Mock<IAdvertisementRepository>();
        mockRepo.Setup(r => r.DeleteAdvertisementAsync(99)).ReturnsAsync(false);
        var service = new AdvertisementService(mockRepo.Object, new MemoryCache(new MemoryCacheOptions()));

        var result = await service.DeleteAdvertisementAsync(99);

        Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
    }

    [Fact]
    public async Task GetAdvertisement_MissingId_ReturnsNotFound()
    {
        var mockRepo = new Mock<IAdvertisementRepository>();
        mockRepo.Setup(r => r.GetAdvertisementAsync(99)).ReturnsAsync((Advertisements?)null);
        var service = new AdvertisementService(mockRepo.Object, new MemoryCache(new MemoryCacheOptions()));

        var result = await service.GetAdvertisementAsync(99);

        Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
    }

    [Fact]
    public async Task GetAdvertisement_CalledTwice_UsesCache()
    {
        var mockRepo = new Mock<IAdvertisementRepository>();
        mockRepo.Setup(r => r.GetAdvertisementAsync(1)).ReturnsAsync(new Advertisements { Id = 1, Title = "Phone" });
        var service = new AdvertisementService(mockRepo.Object, new MemoryCache(new MemoryCacheOptions()));

        await service.GetAdvertisementAsync(1);
        await service.GetAdvertisementAsync(1);

        mockRepo.Verify(r => r.GetAdvertisementAsync(1), Times.Once);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(20, 20)]
    [InlineData(500, 100)]
    public async Task GetAdvertisements_PageSizeOutOfRange_IsClamped(int pageSize, int expected)
    {
        var mockRepo = new Mock<IAdvertisementRepository>();
        mockRepo.Setup(r => r.GetAdvertisementsAsync(It.IsAny<AdvertisementFilter>()))
            .ReturnsAsync((new List<Advertisements>(), 0));
        var service = new AdvertisementService(mockRepo.Object, new MemoryCache(new MemoryCacheOptions()));

        var result = await service.GetAdvertisementsAsync(new AdvertisementFilter { PageSize = pageSize });

        Assert.Equal(expected, result.PageSize);
    }
}
