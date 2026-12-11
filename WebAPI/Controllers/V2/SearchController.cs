using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Asp.Versioning;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.V2;
[Authorize]
[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class SearchController(ISearchService searchService) : ControllerBase
{
    private ISearchService service = searchService;

    [HttpGet]
    public async Task<PagedResponse<List<GetSearchDto>>> GetSearches([FromQuery] SearchFilter filter)
    {
        return await service.GetSearchesAsync(filter);
    }

    [HttpPost]
    public async Task<ApiResponse<bool>> AddSearch(CreateSearchDto dto)
    {
        return await service.AddSearchAsync(dto);
    }

    [HttpDelete]
    public async Task<ApiResponse<bool>> DeleteSearch(int id)
    {
        return await service.DeleteSearchAsync(id);
    }

    [HttpDelete("by-user")]
    public async Task<ApiResponse<bool>> DeleteSearchesByUser(int userId)
    {
        return await service.DeleteSearchesByUserAsync(userId);
    }
}