using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class SearchService(ISearchRepository searchRepository) : ISearchService
{
    private ISearchRepository repository = searchRepository;

    public async Task<ApiResponse<bool>> AddSearchAsync(CreateSearchDto dto)
    {
        var search = new Search()
        {
            Query = dto.Query,
            UserId = dto.UserId
        };
        var res = await repository.AddSearchAsync(search);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Added!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not added.", res);
    }

    public async Task<ApiResponse<bool>> DeleteSearchAsync(int id)
    {
        var res = await repository.DeleteSearchAsync(id);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", res)
        : new ApiResponse<bool>(HttpStatusCode.NotFound, $"Search with id {id} not found.", res);
    }

    public async Task<PagedResponse<List<GetSearchDto>>> GetSearchesAsync(SearchFilter filter)
    {
        filter.Page = Math.Max(1, filter.Page);
        filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);

        var (searches, totalRecords) = await repository.GetSearchesAsync(filter);
        var res = searches.Select(v => new GetSearchDto()
        {
            Id = v.Id,
            Query = v.Query,
            CreatedAt = v.CreatedAt,
            UserId = v.UserId
        }).ToList();
        return new PagedResponse<List<GetSearchDto>>()
        {
            Data = res,
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(totalRecords / (double)filter.PageSize)
        };
    }
    public async Task<ApiResponse<bool>> DeleteSearchesByUserAsync(int userId)
    {
        var res = await repository.DeleteSearchesByUserAsync(userId);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", res)
        : new ApiResponse<bool>(HttpStatusCode.NotFound, $"Searches of user with id {userId} not found.", res);
    }
}