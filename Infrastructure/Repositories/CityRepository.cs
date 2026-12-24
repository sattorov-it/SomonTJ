using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CityRepository(ApplicationDbContext appDbContext) : ICityRepository
{
    private readonly ApplicationDbContext _context = appDbContext;

    public async Task<bool> AddCityAsync(Cities city)
    {
        _context.Cities.Add(city);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> UpdateCityAsync(Cities city)
    {
        var c = await _context.Cities.FirstOrDefaultAsync(x => x.Id == city.Id);
        if (c == null)
        {
            return false;
        }

        c.Name = city.Name;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteCityAsync(int id)
    {
        var city = await _context.Cities.FirstOrDefaultAsync(x => x.Id == id);
        if (city != null)
        {
            _context.Cities.Remove(city);
        }
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<Cities?> GetCityAsync(int id)
    {
        return await _context.Cities.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<(List<Cities> Items, int TotalRecords)> GetCitiesAsync(CityFilter filter)
    {
        var cities = _context.Cities.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            cities = cities.Where(x => EF.Functions.ILike(x.Name, SqlLike.Contains(filter.Name)));
        }

        if (filter.HasAdvertisements.HasValue)
        {
            cities = filter.HasAdvertisements == true
                ? cities.Where(x => x.Advertisements.Count > 0)
                : cities.Where(x => x.Advertisements.Count == 0);
        }

        var totalRecords = await cities.CountAsync();
        var offset = ((long)filter.Page - 1) * filter.PageSize;
        if (offset > int.MaxValue)
        {
            return (new List<Cities>(), totalRecords);
        }

        var items = await cities
            .OrderBy(x => x.Id)
            .Skip((int)offset)
            .Take(filter.PageSize)
            .ToListAsync();

        return (items, totalRecords);
    }
}