using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Moq;
using WebAPI.Controllers.V1;

namespace Tests.Controllers;

public class UsersControllerTests
{
    [Fact]
    public async Task DeleteUser_ExistingId_ReturnsOk()
    {
        var mockService = new Mock<IUserService>();
        mockService.Setup(s => s.DeleteUserAsync(1))
            .ReturnsAsync(new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", true));
        var controller = new UsersController(mockService.Object);

        var result = await controller.DeleteUser(1);

        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        Assert.True(result.Data);
    }

    [Fact]
    public async Task GetUser_MissingId_ReturnsNotFound()
    {
        var mockService = new Mock<IUserService>();
        mockService.Setup(s => s.GetUserAsync(99))
            .ReturnsAsync(new ApiResponse<GetUserDto>(HttpStatusCode.NotFound, "Not found."));
        var controller = new UsersController(mockService.Object);

        var result = await controller.GetUser(99);

        Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
    }

    [Fact]
    public async Task AddUser_ValidDto_CallsService()
    {
        var mockService = new Mock<IUserService>();
        var dto = new CreateUserDto();
        var controller = new UsersController(mockService.Object);

        await controller.AddUser(dto);

        mockService.Verify(s => s.AddUserAsync(dto), Times.Once);
    }
}
