using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class FavoriteRepository(ApplicationDbContext appDbContext) : IFavoriteRepository
{
    private readonly ApplicationDbContext _context = appDbContext;

    public async Task<bool> AddFavoriteAsync(Favorites favorite)
    {
        _context.Favorites.Add(favorite);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<Favorites?> GetFavoriteAsync(int id)
    {
        return await _context.Favorites.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<bool> DeleteFavoriteAsync(int id)
    {
        var favorite = await _context.Favorites.FirstOrDefaultAsync(x => x.Id == id);
        if (favorite != null)
        {
            _context.Favorites.Remove(favorite);
        }
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<(List<Favorites> Items, int TotalRecords)> GetFavoritesAsync(FavoriteFilter filter)
    {
        var favorites = _context.Favorites.AsNoTracking().AsQueryable();

        if (filter.UserId.HasValue)
        {
            favorites = favorites.Where(x => x.UserId == filter.UserId);
        }

        if (filter.AdvertisementId.HasValue)
        {
            favorites = favorites.Where(x => x.AdvertisementId == filter.AdvertisementId);
        }

        var totalRecords = await favorites.CountAsync();
        var offset = ((long)filter.Page - 1) * filter.PageSize;
        if (offset > int.MaxValue)
        {
            return (new List<Favorites>(), totalRecords);
        }

        var items = await favorites
            .OrderBy(x => x.Id)
            .Skip((int)offset)
            .Take(filter.PageSize)
            .ToListAsync();

        return (items, totalRecords);
    }
}