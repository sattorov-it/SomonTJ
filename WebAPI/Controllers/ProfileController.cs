using System.Security.Claims;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ProfileController(IUserService userService) : ControllerBase
{
    private IUserService service = userService;

    [HttpGet]
    public async Task<ApiResponse<GetUserDto>> GetProfile()
    {
        return await service.GetProfileAsync(User.FindFirstValue(ClaimTypes.Email)!);
    }

    [HttpPut]
    public async Task<ApiResponse<bool>> SaveProfile(ProfileDto dto)
    {
        return await service.SaveProfileAsync(User.FindFirstValue(ClaimTypes.Email)!, dto);
    }
}
