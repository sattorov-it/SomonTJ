using Application.DTOs;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface ISearchService
{
    Task<ApiResponse<bool>> AddSearchAsync(CreateSearchDto dto);
    Task<ApiResponse<bool>> DeleteSearchAsync(int id);
    Task<PagedResponse<List<GetSearchDto>>> GetSearchesAsync(SearchFilter filter);
    Task<ApiResponse<bool>> DeleteSearchesByUserAsync(int userId);
}