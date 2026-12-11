using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Asp.Versioning;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.V2;
[Authorize(Roles = "Admin")]
[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class UsersController(IUserService userService) : ControllerBase
{
    private IUserService service = userService;

    [HttpGet]
    public async Task<PagedResponse<List<GetUserDto>>> GetUsers([FromQuery] UserFilter filter)
    {
        return await service.GetUsersAsync(filter);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<GetUserDto>> GetUser(int id)
    {
        return await service.GetUserAsync(id);
    }

    [HttpPost]
    public async Task<ApiResponse<bool>> AddUser(CreateUserDto dto)
    {
        return await service.AddUserAsync(dto);
    }

    [HttpPut]
    public async Task<ApiResponse<bool>> UpdateUser(UpdateUserDto dto)
    {
        return await service.UpdateUserAsync(dto);
    }

    [HttpDelete]
    public async Task<ApiResponse<bool>> DeleteUser(int id)
    {
        return await service.DeleteUserAsync(id);
    }
}