using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class AdvertisementService(IAdvertisementRepository advertisementRepository, IMemoryCache memoryCache) : IAdvertisementService
{
    private IAdvertisementRepository repository = advertisementRepository;
    private IMemoryCache cache = memoryCache;

    public async Task<ApiResponse<bool>> AddAdvertisementAsync(CreateAdvertisementDto dto)
    {
        var advertisement = new Advertisements()
        {
            Title = dto.Title,
            Description = dto.Description,
            Price = dto.Price,
            UserId = dto.UserId,
            CategoryId = dto.CategoryId,
            CityId = dto.CityId
        };
        var res = await repository.AddAdvertisementAsync(advertisement);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Added!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not added.", res);
    }

    public async Task<ApiResponse<bool>> UpdateAdvertisementAsync(UpdateAdvertisementDto dto)
    {
        var advertisement = new Advertisements()
        {
            Id = dto.Id,
            Title = dto.Title,
            Description = dto.Description,
            Price = dto.Price,
            CategoryId = dto.CategoryId,
            CityId = dto.CityId
        };
        var res = await repository.UpdateAdvertisementAsync(advertisement);
        cache.Remove($"advertisement:{dto.Id}");
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Updated!", res)
        : new ApiResponse<bool>(HttpStatusCode.NotFound, $"Advertisement with id {dto.Id} not found.", res);
    }

    public async Task<ApiResponse<bool>> DeleteAdvertisementAsync(int id)
    {
        var res = await repository.DeleteAdvertisementAsync(id);
        cache.Remove($"advertisement:{id}");
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", res)
        : new ApiResponse<bool>(HttpStatusCode.NotFound, $"Advertisement with id {id} not found.", res);
    }

    public async Task<ApiResponse<GetAdvertisementDto>> GetAdvertisementAsync(int id)
    {
        var key = $"advertisement:{id}";

        if (!cache.TryGetValue(key, out GetAdvertisementDto? dto))
        {
            var res = await repository.GetAdvertisementAsync(id);
            if (res == null)
                return new ApiResponse<GetAdvertisementDto>(HttpStatusCode.NotFound, $"Advertisement with id {id} not found.");

            dto = new GetAdvertisementDto()
            {
                Id = res.Id,
                Title = res.Title,
                Description = res.Description,
                Price = res.Price,
                CreatedAt = res.CreatedAt,
                UserId = res.UserId,
                CategoryId = res.CategoryId,
                CityId = res.CityId
            };

            cache.Set(key, dto, new MemoryCacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromMinutes(2),
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30),
                Priority = CacheItemPriority.High
            });
        }

        return new ApiResponse<GetAdvertisementDto>(HttpStatusCode.OK, "Advertisement with given id.", dto!);
    }

    public async Task<PagedResponse<List<GetAdvertisementDto>>> GetAdvertisementsAsync(AdvertisementFilter filter)
    {
        filter.Page = Math.Max(1, filter.Page);
        filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);

        var (advertisements, totalRecords) = await repository.GetAdvertisementsAsync(filter);
        var res = advertisements.Select(v => new GetAdvertisementDto()
        {
            Id = v.Id,
            Title = v.Title,
            Description = v.Description,
            Price = v.Price,
            CreatedAt = v.CreatedAt,
            UserId = v.UserId,
            CategoryId = v.CategoryId,
            CityId = v.CityId
        }).ToList();
        return new PagedResponse<List<GetAdvertisementDto>>()
        {
            Data = res,
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(totalRecords / (double)filter.PageSize)
        };
    }
    public async Task<ApiResponse<List<GetAdvertisementDto>>> GetLatestAdvertisementsAsync(int top)
    {
        top = Math.Clamp(top, 1, 50);

        var advertisements = await repository.GetLatestAdvertisementsAsync(top);
        var res = advertisements.Select(v => new GetAdvertisementDto()
        {
            Id = v.Id,
            Title = v.Title,
            Description = v.Description,
            Price = v.Price,
            CreatedAt = v.CreatedAt,
            UserId = v.UserId,
            CategoryId = v.CategoryId,
            CityId = v.CityId
        }).ToList();
        return new ApiResponse<List<GetAdvertisementDto>>(HttpStatusCode.OK, "Latest advertisements.", res);
    }
    public async Task<ApiResponse<List<GetAdvertisementDto>>> GetMostFavoritedAdvertisementsAsync(int top)
    {
        top = Math.Clamp(top, 1, 50);

        var advertisements = await repository.GetMostFavoritedAdvertisementsAsync(top);
        var res = advertisements.Select(v => new GetAdvertisementDto()
        {
            Id = v.Id,
            Title = v.Title,
            Description = v.Description,
            Price = v.Price,
            CreatedAt = v.CreatedAt,
            UserId = v.UserId,
            CategoryId = v.CategoryId,
            CityId = v.CityId
        }).ToList();
        return new ApiResponse<List<GetAdvertisementDto>>(HttpStatusCode.OK, "Most favorited advertisements.", res);
    }
}