using System.Net;
using Application.DTOs;
using Application.Services;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Moq;

namespace Tests.Services;

public class SearchServiceTests
{
    [Fact]
    public async Task AddSearch_RepositoryReturnsTrue_ReturnsOk()
    {
        var mockRepo = new Mock<ISearchRepository>();
        mockRepo.Setup(r => r.AddSearchAsync(It.IsAny<Search>())).ReturnsAsync(true);
        var service = new SearchService(mockRepo.Object);

        var result = await service.AddSearchAsync(new CreateSearchDto { Query = "phone", UserId = 1 });

        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
    }

    [Fact]
    public async Task DeleteSearch_MissingId_ReturnsNotFound()
    {
        var mockRepo = new Mock<ISearchRepository>();
        mockRepo.Setup(r => r.DeleteSearchAsync(99)).ReturnsAsync(false);
        var service = new SearchService(mockRepo.Object);

        var result = await service.DeleteSearchAsync(99);

        Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(20, 20)]
    [InlineData(500, 100)]
    public async Task GetSearches_PageSizeOutOfRange_IsClamped(int pageSize, int expected)
    {
        var mockRepo = new Mock<ISearchRepository>();
        mockRepo.Setup(r => r.GetSearchesAsync(It.IsAny<SearchFilter>()))
            .ReturnsAsync((new List<Search>(), 0));
        var service = new SearchService(mockRepo.Object);

        var result = await service.GetSearchesAsync(new SearchFilter { PageSize = pageSize });

        Assert.Equal(expected, result.PageSize);
    }
}
