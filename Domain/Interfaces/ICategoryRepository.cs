using Domain.Filters;
using Domain.Models;

namespace Domain.Interfaces;

public interface ICategoryRepository
{
    Task<bool> AddCategoryAsync(Categories category);
    Task<bool> UpdateCategoryAsync(Categories category);
    Task<bool> DeleteCategoryAsync(int id);
    Task<Categories?> GetCategoryAsync(int id);
    Task<(List<Categories> Items, int TotalRecords)> GetCategoriesAsync(CategoryFilter filter);
}