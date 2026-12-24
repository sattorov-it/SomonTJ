using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Services;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Moq;

namespace Tests.Services;

public class SearchServiceTests
{
    private static ICurrentUserService CurrentUser(bool isStaff = true, int? userId = 1)
    {
        var mock = new Mock<ICurrentUserService>();
        mock.Setup(c => c.IsStaff).Returns(isStaff);
        mock.Setup(c => c.GetUserIdAsync()).ReturnsAsync(userId);
        return mock.Object;
    }

    [Fact]
    public async Task AddSearch_RepositoryReturnsTrue_ReturnsOk()
    {
        var mockRepo = new Mock<ISearchRepository>();
        mockRepo.Setup(r => r.AddSearchAsync(It.IsAny<Search>())).ReturnsAsync(true);
        var service = new SearchService(mockRepo.Object, CurrentUser());

        var result = await service.AddSearchAsync(new CreateSearchDto { Query = "phone", UserId = 1 });

        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
    }

    [Fact]
    public async Task DeleteSearch_MissingId_ReturnsNotFound()
    {
        var mockRepo = new Mock<ISearchRepository>();
        mockRepo.Setup(r => r.DeleteSearchAsync(99)).ReturnsAsync(false);
        var service = new SearchService(mockRepo.Object, CurrentUser());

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
        var service = new SearchService(mockRepo.Object, CurrentUser());

        var result = await service.GetSearchesAsync(new SearchFilter { PageSize = pageSize });

        Assert.Equal(expected, result.PageSize);
    }

    [Fact]
    public async Task DeleteSearch_NotOwner_ReturnsForbidden()
    {
        var mockRepo = new Mock<ISearchRepository>();
        mockRepo.Setup(r => r.GetSearchAsync(1)).ReturnsAsync(new Search { Id = 1, UserId = 2 });
        var service = new SearchService(mockRepo.Object, CurrentUser(false));

        var result = await service.DeleteSearchAsync(1);

        Assert.Equal(HttpStatusCode.Forbidden, result.StatusCode);
    }
}
