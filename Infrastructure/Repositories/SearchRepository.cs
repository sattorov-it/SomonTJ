using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class SearchRepository(ApplicationDbContext appDbContext) : ISearchRepository
{
    private readonly ApplicationDbContext _context = appDbContext;

    public async Task<bool> AddSearchAsync(Search search)
    {
        _context.Search.Add(search);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<Search?> GetSearchAsync(int id)
    {
        return await _context.Search.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<bool> DeleteSearchAsync(int id)
    {
        var search = await _context.Search.FirstOrDefaultAsync(x => x.Id == id);
        if (search != null)
        {
            _context.Search.Remove(search);
        }
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<(List<Search> Items, int TotalRecords)> GetSearchesAsync(SearchFilter filter)
    {
        var searches = _context.Search.AsNoTracking().AsQueryable();

        if (filter.UserId.HasValue)
        {
            searches = searches.Where(x => x.UserId == filter.UserId);
        }

        if (!string.IsNullOrWhiteSpace(filter.Query))
        {
            searches = searches.Where(x => EF.Functions.ILike(x.Query, SqlLike.Contains(filter.Query)));
        }

        var totalRecords = await searches.CountAsync();
        var offset = ((long)filter.Page - 1) * filter.PageSize;
        if (offset > int.MaxValue)
        {
            return (new List<Search>(), totalRecords);
        }

        var items = await searches
            .OrderBy(x => x.Id)
            .Skip((int)offset)
            .Take(filter.PageSize)
            .ToListAsync();

        return (items, totalRecords);
    }

    public async Task<bool> DeleteSearchesByUserAsync(int userId)
    {
        var searches = await _context.Search.Where(x => x.UserId == userId).ToListAsync();
        _context.Search.RemoveRange(searches);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }
}