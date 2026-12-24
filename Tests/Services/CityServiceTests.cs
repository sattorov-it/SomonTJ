using System.Net;
using Application.DTOs;
using Application.Services;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Moq;
using Microsoft.Extensions.Caching.Memory;

namespace Tests.Services;

public class CityServiceTests
{
    [Fact]
    public async Task AddCity_RepositoryReturnsTrue_ReturnsOk()
    {
        var mockRepo = new Mock<ICityRepository>();
        mockRepo.Setup(r => r.AddCityAsync(It.IsAny<Cities>())).ReturnsAsync(true);
        var service = new CityService(mockRepo.Object, new MemoryCache(new MemoryCacheOptions()));

        var result = await service.AddCityAsync(new CreateCityDto { Name = "Dushanbe" });

        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
    }

    [Fact]
    public async Task DeleteCity_MissingId_ReturnsNotFound()
    {
        var mockRepo = new Mock<ICityRepository>();
        mockRepo.Setup(r => r.DeleteCityAsync(99)).ReturnsAsync(false);
        var service = new CityService(mockRepo.Object, new MemoryCache(new MemoryCacheOptions()));

        var result = await service.DeleteCityAsync(99);

        Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
    }

    [Fact]
    public async Task GetCity_MissingId_ReturnsNotFound()
    {
        var mockRepo = new Mock<ICityRepository>();
        mockRepo.Setup(r => r.GetCityAsync(99)).ReturnsAsync((Cities?)null);
        var service = new CityService(mockRepo.Object, new MemoryCache(new MemoryCacheOptions()));

        var result = await service.GetCityAsync(99);

        Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
    }

    [Fact]
    public async Task GetCity_CalledTwice_UsesCache()
    {
        var mockRepo = new Mock<ICityRepository>();
        mockRepo.Setup(r => r.GetCityAsync(1)).ReturnsAsync(new Cities { Id = 1, Name = "Dushanbe" });
        var service = new CityService(mockRepo.Object, new MemoryCache(new MemoryCacheOptions()));

        await service.GetCityAsync(1);
        await service.GetCityAsync(1);

        mockRepo.Verify(r => r.GetCityAsync(1), Times.Once);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(20, 20)]
    [InlineData(500, 100)]
    public async Task GetCities_PageSizeOutOfRange_IsClamped(int pageSize, int expected)
    {
        var mockRepo = new Mock<ICityRepository>();
        mockRepo.Setup(r => r.GetCitiesAsync(It.IsAny<CityFilter>()))
            .ReturnsAsync((new List<Cities>(), 0));
        var service = new CityService(mockRepo.Object, new MemoryCache(new MemoryCacheOptions()));

        var result = await service.GetCitiesAsync(new CityFilter { PageSize = pageSize });

        Assert.Equal(expected, result.PageSize);
    }
}
