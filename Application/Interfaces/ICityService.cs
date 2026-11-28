using Application.DTOs;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface ICityService
{
    Task<ApiResponse<bool>> AddCityAsync(CreateCityDto dto);
    Task<ApiResponse<bool>> UpdateCityAsync(UpdateCityDto dto);
    Task<ApiResponse<bool>> DeleteCityAsync(int id);
    Task<ApiResponse<GetCityDto>> GetCityAsync(int id);
    Task<PagedResponse<List<GetCityDto>>> GetCitiesAsync(CityFilter filter);
}