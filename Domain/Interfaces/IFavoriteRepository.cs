using Domain.Filters;
using Domain.Models;

namespace Domain.Interfaces;

public interface IFavoriteRepository
{
    Task<bool> AddFavoriteAsync(Favorites favorite);
    Task<bool> DeleteFavoriteAsync(int id);
    Task<Favorites?> GetFavoriteAsync(int id);
    Task<(List<Favorites> Items, int TotalRecords)> GetFavoritesAsync(FavoriteFilter filter);
}