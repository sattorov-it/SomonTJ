using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CategoryRepository(ApplicationDbContext appDbContext) : ICategoryRepository
{
    private readonly ApplicationDbContext _context = appDbContext;

    public async Task<bool> AddCategoryAsync(Categories category)
    {
        _context.Categories.Add(category);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> UpdateCategoryAsync(Categories category)
    {
        var c = await _context.Categories.FirstOrDefaultAsync(x => x.Id == category.Id);
        if (c == null)
        {
            return false;
        }

        c.Name = category.Name;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(x => x.Id == id);
        if (category != null)
        {
            _context.Categories.Remove(category);
        }
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<Categories?> GetCategoryAsync(int id)
    {
        return await _context.Categories.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<(List<Categories> Items, int TotalRecords)> GetCategoriesAsync(CategoryFilter filter)
    {
        var categories = _context.Categories.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            categories = categories.Where(x => EF.Functions.ILike(x.Name, SqlLike.Contains(filter.Name)));
        }

        if (filter.HasAdvertisements.HasValue)
        {
            categories = filter.HasAdvertisements == true
                ? categories.Where(x => x.Advertisements.Count > 0)
                : categories.Where(x => x.Advertisements.Count == 0);
        }

        var totalRecords = await categories.CountAsync();
        var offset = ((long)filter.Page - 1) * filter.PageSize;
        if (offset > int.MaxValue)
        {
            return (new List<Categories>(), totalRecords);
        }

        var items = await categories
            .OrderBy(x => x.Id)
            .Skip((int)offset)
            .Take(filter.PageSize)
            .ToListAsync();

        return (items, totalRecords);
    }
}