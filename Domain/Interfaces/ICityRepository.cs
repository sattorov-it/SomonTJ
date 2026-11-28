using Domain.Filters;
using Domain.Models;

namespace Domain.Interfaces;

public interface ICityRepository
{
    Task<bool> AddCityAsync(Cities city);
    Task<bool> UpdateCityAsync(Cities city);
    Task<bool> DeleteCityAsync(int id);
    Task<Cities?> GetCityAsync(int id);
    Task<(List<Cities> Items, int TotalRecords)> GetCitiesAsync(CityFilter filter);
}