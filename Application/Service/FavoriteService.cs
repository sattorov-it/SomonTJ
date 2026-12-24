using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Mappers;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class FavoriteService(IFavoriteRepository favoriteRepository, ICurrentUserService currentUserService) : IFavoriteService
{
    private IFavoriteRepository repository = favoriteRepository;
    private ICurrentUserService currentUser = currentUserService;

    public async Task<ApiResponse<bool>> AddFavoriteAsync(CreateFavoriteDto dto)
    {
        var myId = await currentUser.GetUserIdAsync();
        if (!currentUser.IsStaff || dto.UserId == 0)
        {
            if (myId == null)
                return new ApiResponse<bool>(HttpStatusCode.Forbidden, "Сначала заполните профиль.", false);
            dto.UserId = myId.Value;
        }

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
        if (!currentUser.IsStaff)
        {
            var favorite = await repository.GetFavoriteAsync(id);
            if (favorite != null && favorite.UserId != await currentUser.GetUserIdAsync())
                return new ApiResponse<bool>(HttpStatusCode.Forbidden, "Это не ваша запись.", false);
        }

        var res = await repository.DeleteFavoriteAsync(id);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", res)
        : new ApiResponse<bool>(HttpStatusCode.NotFound, $"Favorite with id {id} not found.", res);
    }

    public async Task<PagedResponse<List<GetFavoriteDto>>> GetFavoritesAsync(FavoriteFilter filter)
    {
        filter.Page = Math.Max(1, filter.Page);
        filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);

        if (!currentUser.IsStaff)
        {
            // обычный пользователь видит только свои записи
            filter.UserId = await currentUser.GetUserIdAsync() ?? 0;
        }

        var (favorites, totalRecords) = await repository.GetFavoritesAsync(filter);
        var res = favorites.Select(v => v.ToDto()).ToList();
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