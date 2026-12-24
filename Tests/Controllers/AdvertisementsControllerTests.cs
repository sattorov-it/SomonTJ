using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Moq;
using WebAPI.Controllers.V1;

namespace Tests.Controllers;

public class AdvertisementsControllerTests
{
    [Fact]
    public async Task DeleteAdvertisement_ExistingId_ReturnsOk()
    {
        var mockService = new Mock<IAdvertisementService>();
        mockService.Setup(s => s.DeleteAdvertisementAsync(1))
            .ReturnsAsync(new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", true));
        var controller = new AdvertisementsController(mockService.Object);

        var result = await controller.DeleteAdvertisement(1);

        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        Assert.True(result.Data);
    }

    [Fact]
    public async Task GetAdvertisement_MissingId_ReturnsNotFound()
    {
        var mockService = new Mock<IAdvertisementService>();
        mockService.Setup(s => s.GetAdvertisementAsync(99))
            .ReturnsAsync(new ApiResponse<GetAdvertisementDto>(HttpStatusCode.NotFound, "Not found."));
        var controller = new AdvertisementsController(mockService.Object);

        var result = await controller.GetAdvertisement(99);

        Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
    }

    [Fact]
    public async Task AddAdvertisement_ValidDto_CallsService()
    {
        var mockService = new Mock<IAdvertisementService>();
        var dto = new CreateAdvertisementDto();
        var controller = new AdvertisementsController(mockService.Object);

        await controller.AddAdvertisement(dto);

        mockService.Verify(s => s.AddAdvertisementAsync(dto), Times.Once);
    }
}
