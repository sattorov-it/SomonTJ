using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Moq;
using WebAPI.Controllers.V1;

namespace Tests.Controllers;

public class CitiesControllerTests
{
    [Fact]
    public async Task DeleteCity_ExistingId_ReturnsOk()
    {
        var mockService = new Mock<ICityService>();
        mockService.Setup(s => s.DeleteCityAsync(1))
            .ReturnsAsync(new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", true));
        var controller = new CitiesController(mockService.Object);

        var result = await controller.DeleteCity(1);

        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        Assert.True(result.Data);
    }

    [Fact]
    public async Task GetCity_MissingId_ReturnsNotFound()
    {
        var mockService = new Mock<ICityService>();
        mockService.Setup(s => s.GetCityAsync(99))
            .ReturnsAsync(new ApiResponse<GetCityDto>(HttpStatusCode.NotFound, "Not found."));
        var controller = new CitiesController(mockService.Object);

        var result = await controller.GetCity(99);

        Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
    }

    [Fact]
    public async Task AddCity_ValidDto_CallsService()
    {
        var mockService = new Mock<ICityService>();
        var dto = new CreateCityDto();
        var controller = new CitiesController(mockService.Object);

        await controller.AddCity(dto);

        mockService.Verify(s => s.AddCityAsync(dto), Times.Once);
    }
}
