using Application.DTOs;
using Domain.Models;

namespace Application.Mappers;

public static class FavoriteMapper
{
    public static GetFavoriteDto ToDto(this Favorites model)
    {
        return new GetFavoriteDto()
        {
            Id = model.Id,
            UserId = model.UserId,
            AdvertisementId = model.AdvertisementId
        };
    }
}
