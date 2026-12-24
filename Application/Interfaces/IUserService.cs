using Application.DTOs;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface IUserService
{
    Task<ApiResponse<bool>> AddUserAsync(CreateUserDto dto);
    Task<ApiResponse<bool>> UpdateUserAsync(UpdateUserDto dto);
    Task<ApiResponse<bool>> DeleteUserAsync(int id);
    Task<ApiResponse<GetUserDto>> GetUserAsync(int id);
    Task<ApiResponse<GetUserDto>> GetProfileAsync(string email);
    Task<ApiResponse<bool>> SaveProfileAsync(string email, ProfileDto dto);
    Task<PagedResponse<List<GetUserDto>>> GetUsersAsync(UserFilter filter);
}