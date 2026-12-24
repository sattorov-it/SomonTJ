using Application.DTOs;
using Domain.Models;

namespace Application.Mappers;

public static class AdvertisementMapper
{
    public static GetAdvertisementDto ToDto(this Advertisements model)
    {
        return new GetAdvertisementDto()
        {
            Id = model.Id,
            Title = model.Title,
            Description = model.Description,
            Price = model.Price,
            CreatedAt = model.CreatedAt,
            UserId = model.UserId,
            CategoryId = model.CategoryId,
            CityId = model.CityId
        };
    }
}
