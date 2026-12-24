using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Moq;
using WebAPI.Controllers.V1;

namespace Tests.Controllers;

public class CategoriesControllerTests
{
    [Fact]
    public async Task DeleteCategory_ExistingId_ReturnsOk()
    {
        var mockService = new Mock<ICategoryService>();
        mockService.Setup(s => s.DeleteCategoryAsync(1))
            .ReturnsAsync(new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", true));
        var controller = new CategoriesController(mockService.Object);

        var result = await controller.DeleteCategory(1);

        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        Assert.True(result.Data);
    }

    [Fact]
    public async Task GetCategory_MissingId_ReturnsNotFound()
    {
        var mockService = new Mock<ICategoryService>();
        mockService.Setup(s => s.GetCategoryAsync(99))
            .ReturnsAsync(new ApiResponse<GetCategoryDto>(HttpStatusCode.NotFound, "Not found."));
        var controller = new CategoriesController(mockService.Object);

        var result = await controller.GetCategory(99);

        Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
    }

    [Fact]
    public async Task AddCategory_ValidDto_CallsService()
    {
        var mockService = new Mock<ICategoryService>();
        var dto = new CreateCategoryDto();
        var controller = new CategoriesController(mockService.Object);

        await controller.AddCategory(dto);

        mockService.Verify(s => s.AddCategoryAsync(dto), Times.Once);
    }
}
