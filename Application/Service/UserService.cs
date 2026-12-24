using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Mappers;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Identity;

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
            CityId = dto.CityId
        };
        user.Password = new PasswordHasher<Users>().HashPassword(user, dto.Password);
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
        ? new ApiResponse<GetUserDto>(HttpStatusCode.OK, "User with given id.", res.ToDto())
        : new ApiResponse<GetUserDto>(HttpStatusCode.NotFound, $"User with id {id} not found.");
    }

    public async Task<ApiResponse<GetUserDto>> GetProfileAsync(string email)
    {
        var res = await repository.GetUserByEmailAsync(email);
        return res != null
        ? new ApiResponse<GetUserDto>(HttpStatusCode.OK, "Profile.", res.ToDto())
        : new ApiResponse<GetUserDto>(HttpStatusCode.NotFound, "Профиль ещё не заполнен.");
    }

    public async Task<ApiResponse<bool>> SaveProfileAsync(string email, ProfileDto dto)
    {
        var existing = await repository.GetUserByEmailAsync(email);
        var user = new Users()
        {
            Id = existing?.Id ?? 0,
            FullName = dto.FullName,
            Email = existing?.Email ?? email,
            Phone = dto.Phone,
            CityId = dto.CityId
        };

        bool res;
        if (existing == null)
        {
            // вход идёт через Identity, этот пароль нигде не используется
            user.Password = new PasswordHasher<Users>().HashPassword(user, Guid.NewGuid().ToString());
            res = await repository.AddUserAsync(user);
        }
        else
        {
            res = await repository.UpdateUserAsync(user);
        }

        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Профиль сохранён.", true)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Профиль не сохранён.", false);
    }

    public async Task<PagedResponse<List<GetUserDto>>> GetUsersAsync(UserFilter filter)
    {
        filter.Page = Math.Max(1, filter.Page);
        filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);

        var (users, totalRecords) = await repository.GetUsersAsync(filter);
        var res = users.Select(v => v.ToDto()).ToList();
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