using Domain.Filters;
using Domain.Models;

namespace Domain.Interfaces;

public interface ISearchRepository
{
    Task<bool> AddSearchAsync(Search search);
    Task<bool> DeleteSearchAsync(int id);
    Task<Search?> GetSearchAsync(int id);
    Task<(List<Search> Items, int TotalRecords)> GetSearchesAsync(SearchFilter filter);
    Task<bool> DeleteSearchesByUserAsync(int userId);
}