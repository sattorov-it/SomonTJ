using Application.DTOs;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface IFavoriteService
{
    Task<ApiResponse<bool>> AddFavoriteAsync(CreateFavoriteDto dto);
    Task<ApiResponse<bool>> DeleteFavoriteAsync(int id);
    Task<PagedResponse<List<GetFavoriteDto>>> GetFavoritesAsync(FavoriteFilter filter);
}