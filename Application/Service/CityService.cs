using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class CityService(ICityRepository cityRepository, IMemoryCache memoryCache) : ICityService
{
    private ICityRepository repository = cityRepository;
    private IMemoryCache cache = memoryCache;

    public async Task<ApiResponse<bool>> AddCityAsync(CreateCityDto dto)
    {
        var city = new Cities()
        {
            Name = dto.Name
        };
        var res = await repository.AddCityAsync(city);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Added!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not added.", res);
    }

    public async Task<ApiResponse<bool>> UpdateCityAsync(UpdateCityDto dto)
    {
        var city = new Cities()
        {
            Id = dto.Id,
            Name = dto.Name
        };
        var res = await repository.UpdateCityAsync(city);
        cache.Remove($"city:{dto.Id}");
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Updated!", res)
        : new ApiResponse<bool>(HttpStatusCode.NotFound, $"City with id {dto.Id} not found.", res);
    }

    public async Task<ApiResponse<bool>> DeleteCityAsync(int id)
    {
        var res = await repository.DeleteCityAsync(id);
        cache.Remove($"city:{id}");
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", res)
        : new ApiResponse<bool>(HttpStatusCode.NotFound, $"City with id {id} not found.", res);
    }

    public async Task<ApiResponse<GetCityDto>> GetCityAsync(int id)
    {
        var key = $"city:{id}";

        if (!cache.TryGetValue(key, out GetCityDto? dto))
        {
            var res = await repository.GetCityAsync(id);
            if (res == null)
                return new ApiResponse<GetCityDto>(HttpStatusCode.NotFound, $"City with id {id} not found.");

            dto = new GetCityDto()
            {
                Id = res.Id,
                Name = res.Name
            };

            cache.Set(key, dto, new MemoryCacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromMinutes(2),
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30),
                Priority = CacheItemPriority.High
            });
        }

        return new ApiResponse<GetCityDto>(HttpStatusCode.OK, "City with given id.", dto!);
    }

    public async Task<PagedResponse<List<GetCityDto>>> GetCitiesAsync(CityFilter filter)
    {
        filter.Page = Math.Max(1, filter.Page);
        filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);

        var (cities, totalRecords) = await repository.GetCitiesAsync(filter);
        var res = cities.Select(v => new GetCityDto()
        {
            Id = v.Id,
            Name = v.Name
        }).ToList();
        return new PagedResponse<List<GetCityDto>>()
        {
            Data = res,
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(totalRecords / (double)filter.PageSize)
        };
    }
}