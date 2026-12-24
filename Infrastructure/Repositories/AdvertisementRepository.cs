using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AdvertisementRepository(ApplicationDbContext appDbContext) : IAdvertisementRepository
{
    private readonly ApplicationDbContext _context = appDbContext;

    public async Task<bool> AddAdvertisementAsync(Advertisements advertisement)
    {
        _context.Advertisements.Add(advertisement);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> UpdateAdvertisementAsync(Advertisements advertisement)
    {
        var a = await _context.Advertisements.FirstOrDefaultAsync(x => x.Id == advertisement.Id);
        if (a == null)
        {
            return false;
        }

        a.Title = advertisement.Title;
        a.Description = advertisement.Description;
        a.Price = advertisement.Price;
        a.CategoryId = advertisement.CategoryId;
        a.CityId = advertisement.CityId;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAdvertisementAsync(int id)
    {
        var advertisement = await _context.Advertisements.FirstOrDefaultAsync(x => x.Id == id);
        if (advertisement != null)
        {
            // сначала удаляем это объявление из избранного
            var favorites = await _context.Favorites.Where(x => x.AdvertisementId == id).ToListAsync();
            _context.Favorites.RemoveRange(favorites);
            _context.Advertisements.Remove(advertisement);
        }
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<Advertisements?> GetAdvertisementAsync(int id)
    {
        return await _context.Advertisements.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<(List<Advertisements> Items, int TotalRecords)> GetAdvertisementsAsync(AdvertisementFilter filter)
    {
        var advertisements = _context.Advertisements.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Title))
        {
            advertisements = advertisements.Where(x => EF.Functions.ILike(x.Title, SqlLike.Contains(filter.Title)));
        }

        if (filter.UserId.HasValue)
        {
            advertisements = advertisements.Where(x => x.UserId == filter.UserId);
        }

        if (filter.CategoryId.HasValue)
        {
            advertisements = advertisements.Where(x => x.CategoryId == filter.CategoryId);
        }

        if (filter.CityId.HasValue)
        {
            advertisements = advertisements.Where(x => x.CityId == filter.CityId);
        }

        if (filter.MinPrice.HasValue)
        {
            advertisements = advertisements.Where(x => x.Price >= filter.MinPrice);
        }

        if (filter.MaxPrice.HasValue)
        {
            advertisements = advertisements.Where(x => x.Price <= filter.MaxPrice);
        }
        if (!string.IsNullOrWhiteSpace(filter.Description))
        {
            advertisements = advertisements.Where(x => x.Description != null && EF.Functions.ILike(x.Description, SqlLike.Contains(filter.Description)));
        }

        var totalRecords = await advertisements.CountAsync();
        var offset = ((long)filter.Page - 1) * filter.PageSize;
        if (offset > int.MaxValue)
        {
            return (new List<Advertisements>(), totalRecords);
        }

        var items = await advertisements
            .OrderBy(x => x.Id)
            .Skip((int)offset)
            .Take(filter.PageSize)
            .ToListAsync();

        return (items, totalRecords);
    }

    public async Task<List<Advertisements>> GetLatestAdvertisementsAsync(int top)
    {
        return await _context.Advertisements
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .Take(top)
            .ToListAsync();
    }

    public async Task<List<Advertisements>> GetMostFavoritedAdvertisementsAsync(int top)
    {
        return await _context.Advertisements
            .AsNoTracking()
            .Where(x => x.Favorites.Count > 0)
            .OrderByDescending(x => x.Favorites.Count)
            .Take(top)
            .ToListAsync();
    }
}