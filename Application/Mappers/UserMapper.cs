using Application.DTOs;
using Domain.Models;

namespace Application.Mappers;

public static class UserMapper
{
    public static GetUserDto ToDto(this Users model)
    {
        return new GetUserDto()
        {
            Id = model.Id,
            FullName = model.FullName,
            Email = model.Email,
            Phone = model.Phone,
            CityId = model.CityId
        };
    }
}
