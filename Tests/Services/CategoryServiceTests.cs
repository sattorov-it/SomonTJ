using System.Net;
using Application.DTOs;
using Application.Services;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Moq;
using Microsoft.Extensions.Caching.Memory;

namespace Tests.Services;

public class CategoryServiceTests
{
    [Fact]
    public async Task AddCategory_RepositoryReturnsTrue_ReturnsOk()
    {
        var mockRepo = new Mock<ICategoryRepository>();
        mockRepo.Setup(r => r.AddCategoryAsync(It.IsAny<Categories>())).ReturnsAsync(true);
        var service = new CategoryService(mockRepo.Object, new MemoryCache(new MemoryCacheOptions()));

        var result = await service.AddCategoryAsync(new CreateCategoryDto { Name = "Cars" });

        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
    }

    [Fact]
    public async Task DeleteCategory_MissingId_ReturnsNotFound()
    {
        var mockRepo = new Mock<ICategoryRepository>();
        mockRepo.Setup(r => r.DeleteCategoryAsync(99)).ReturnsAsync(false);
        var service = new CategoryService(mockRepo.Object, new MemoryCache(new MemoryCacheOptions()));

        var result = await service.DeleteCategoryAsync(99);

        Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
    }

    [Fact]
    public async Task GetCategory_MissingId_ReturnsNotFound()
    {
        var mockRepo = new Mock<ICategoryRepository>();
        mockRepo.Setup(r => r.GetCategoryAsync(99)).ReturnsAsync((Categories?)null);
        var service = new CategoryService(mockRepo.Object, new MemoryCache(new MemoryCacheOptions()));

        var result = await service.GetCategoryAsync(99);

        Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
    }

    [Fact]
    public async Task GetCategory_CalledTwice_UsesCache()
    {
        var mockRepo = new Mock<ICategoryRepository>();
        mockRepo.Setup(r => r.GetCategoryAsync(1)).ReturnsAsync(new Categories { Id = 1, Name = "Cars" });
        var service = new CategoryService(mockRepo.Object, new MemoryCache(new MemoryCacheOptions()));

        await service.GetCategoryAsync(1);
        await service.GetCategoryAsync(1);

        mockRepo.Verify(r => r.GetCategoryAsync(1), Times.Once);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(20, 20)]
    [InlineData(500, 100)]
    public async Task GetCategories_PageSizeOutOfRange_IsClamped(int pageSize, int expected)
    {
        var mockRepo = new Mock<ICategoryRepository>();
        mockRepo.Setup(r => r.GetCategoriesAsync(It.IsAny<CategoryFilter>()))
            .ReturnsAsync((new List<Categories>(), 0));
        var service = new CategoryService(mockRepo.Object, new MemoryCache(new MemoryCacheOptions()));

        var result = await service.GetCategoriesAsync(new CategoryFilter { PageSize = pageSize });

        Assert.Equal(expected, result.PageSize);
    }
}
