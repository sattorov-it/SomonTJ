using Application.DTOs;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface ICategoryService
{
    Task<ApiResponse<bool>> AddCategoryAsync(CreateCategoryDto dto);
    Task<ApiResponse<bool>> UpdateCategoryAsync(UpdateCategoryDto dto);
    Task<ApiResponse<bool>> DeleteCategoryAsync(int id);
    Task<ApiResponse<GetCategoryDto>> GetCategoryAsync(int id);
    Task<PagedResponse<List<GetCategoryDto>>> GetCategoriesAsync(CategoryFilter filter);
}