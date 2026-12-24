using Application.DTOs;
using Domain.Models;

namespace Application.Mappers;

public static class CityMapper
{
    public static GetCityDto ToDto(this Cities model)
    {
        return new GetCityDto()
        {
            Id = model.Id,
            Name = model.Name
        };
    }
}
