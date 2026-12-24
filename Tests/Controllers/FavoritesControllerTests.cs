using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Moq;
using WebAPI.Controllers.V1;

namespace Tests.Controllers;

public class FavoritesControllerTests
{
    [Fact]
    public async Task DeleteFavorite_ExistingId_ReturnsOk()
    {
        var mockService = new Mock<IFavoriteService>();
        mockService.Setup(s => s.DeleteFavoriteAsync(1))
            .ReturnsAsync(new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", true));
        var controller = new FavoritesController(mockService.Object);

        var result = await controller.DeleteFavorite(1);

        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        Assert.True(result.Data);
    }

    [Fact]
    public async Task AddFavorite_ValidDto_CallsService()
    {
        var mockService = new Mock<IFavoriteService>();
        var dto = new CreateFavoriteDto();
        var controller = new FavoritesController(mockService.Object);

        await controller.AddFavorite(dto);

        mockService.Verify(s => s.AddFavoriteAsync(dto), Times.Once);
    }
}
