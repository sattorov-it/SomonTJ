using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class FavoriteService(IFavoriteRepository favoriteRepository) : IFavoriteService
{
    private IFavoriteRepository repository = favoriteRepository;

    public async Task<ApiResponse<bool>> AddFavoriteAsync(CreateFavoriteDto dto)
    {
        var favorite = new Favorites()
        {
            UserId = dto.UserId,
            AdvertisementId = dto.AdvertisementId
        };
        var res = await repository.AddFavoriteAsync(favorite);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Added!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not added.", res);
    }

    public async Task<ApiResponse<bool>> DeleteFavoriteAsync(int id)
    {
        var res = await repository.DeleteFavoriteAsync(id);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", res)
        : new ApiResponse<bool>(HttpStatusCode.NotFound, $"Favorite with id {id} not found.", res);
    }

    public async Task<PagedResponse<List<GetFavoriteDto>>> GetFavoritesAsync(FavoriteFilter filter)
    {
        filter.Page = Math.Max(1, filter.Page);
        filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);

        var (favorites, totalRecords) = await repository.GetFavoritesAsync(filter);
        var res = favorites.Select(v => new GetFavoriteDto()
        {
            Id = v.Id,
            UserId = v.UserId,
            AdvertisementId = v.AdvertisementId
        }).ToList();
        return new PagedResponse<List<GetFavoriteDto>>()
        {
            Data = res,
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(totalRecords / (double)filter.PageSize)
        };
    }
}