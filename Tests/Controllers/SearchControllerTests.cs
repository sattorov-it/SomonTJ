using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Moq;
using WebAPI.Controllers.V1;

namespace Tests.Controllers;

public class SearchControllerTests
{
    [Fact]
    public async Task DeleteSearch_ExistingId_ReturnsOk()
    {
        var mockService = new Mock<ISearchService>();
        mockService.Setup(s => s.DeleteSearchAsync(1))
            .ReturnsAsync(new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", true));
        var controller = new SearchController(mockService.Object);

        var result = await controller.DeleteSearch(1);

        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        Assert.True(result.Data);
    }

    [Fact]
    public async Task AddSearch_ValidDto_CallsService()
    {
        var mockService = new Mock<ISearchService>();
        var dto = new CreateSearchDto();
        var controller = new SearchController(mockService.Object);

        await controller.AddSearch(dto);

        mockService.Verify(s => s.AddSearchAsync(dto), Times.Once);
    }
}
