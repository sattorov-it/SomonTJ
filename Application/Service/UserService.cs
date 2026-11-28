using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class UserService(IUserRepository userRepository) : IUserService
{
    private IUserRepository repository = userRepository;

    public async Task<ApiResponse<bool>> AddUserAsync(CreateUserDto dto)
    {
        var user = new Users()
        {
            FullName = dto.FullName,
            Email = dto.Email,
            Phone = dto.Phone,
            Password = dto.Password,
            CityId = dto.CityId
        };
        var res = await repository.AddUserAsync(user);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Added!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not added.", res);
    }

    public async Task<ApiResponse<bool>> UpdateUserAsync(UpdateUserDto dto)
    {
        var user = new Users()
        {
            Id = dto.Id,
            FullName = dto.FullName,
            Email = dto.Email,
            Phone = dto.Phone,
            CityId = dto.CityId
        };
        var res = await repository.UpdateUserAsync(user);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Updated!", res)
        : new ApiResponse<bool>(HttpStatusCode.NotFound, $"User with id {dto.Id} not found.", res);
    }

    public async Task<ApiResponse<bool>> DeleteUserAsync(int id)
    {
        var res = await repository.DeleteUserAsync(id);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", res)
        : new ApiResponse<bool>(HttpStatusCode.NotFound, $"User with id {id} not found.", res);
    }

    public async Task<ApiResponse<GetUserDto>> GetUserAsync(int id)
    {
        var res = await repository.GetUserAsync(id);
        return res != null
        ? new ApiResponse<GetUserDto>(HttpStatusCode.OK, "User with given id.", new GetUserDto()
        {
            Id = res.Id,
            FullName = res.FullName,
            Email = res.Email,
            Phone = res.Phone,
            CityId = res.CityId
        })
        : new ApiResponse<GetUserDto>(HttpStatusCode.NotFound, $"User with id {id} not found.");
    }

    public async Task<PagedResponse<List<GetUserDto>>> GetUsersAsync(UserFilter filter)
    {
        filter.Page = Math.Max(1, filter.Page);
        filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);

        var (users, totalRecords) = await repository.GetUsersAsync(filter);
        var res = users.Select(v => new GetUserDto()
        {
            Id = v.Id,
            FullName = v.FullName,
            Email = v.Email,
            Phone = v.Phone,
            CityId = v.CityId
        }).ToList();
        return new PagedResponse<List<GetUserDto>>()
        {
            Data = res,
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(totalRecords / (double)filter.PageSize)
        };
    }
}