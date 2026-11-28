using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class CategoryService(ICategoryRepository categoryRepository) : ICategoryService
{
    private ICategoryRepository repository = categoryRepository;

    public async Task<ApiResponse<bool>> AddCategoryAsync(CreateCategoryDto dto)
    {
        var category = new Categories()
        {
            Name = dto.Name
        };
        var res = await repository.AddCategoryAsync(category);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Added!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not added.", res);
    }

    public async Task<ApiResponse<bool>> UpdateCategoryAsync(UpdateCategoryDto dto)
    {
        var category = new Categories()
        {
            Id = dto.Id,
            Name = dto.Name
        };
        var res = await repository.UpdateCategoryAsync(category);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Updated!", res)
        : new ApiResponse<bool>(HttpStatusCode.NotFound, $"Category with id {dto.Id} not found.", res);
    }

    public async Task<ApiResponse<bool>> DeleteCategoryAsync(int id)
    {
        var res = await repository.DeleteCategoryAsync(id);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", res)
        : new ApiResponse<bool>(HttpStatusCode.NotFound, $"Category with id {id} not found.", res);
    }

    public async Task<ApiResponse<GetCategoryDto>> GetCategoryAsync(int id)
    {
        var res = await repository.GetCategoryAsync(id);
        return res != null
        ? new ApiResponse<GetCategoryDto>(HttpStatusCode.OK, "Category with given id.", new GetCategoryDto()
        {
            Id = res.Id,
            Name = res.Name
        })
        : new ApiResponse<GetCategoryDto>(HttpStatusCode.NotFound, $"Category with id {id} not found.");
    }

    public async Task<PagedResponse<List<GetCategoryDto>>> GetCategoriesAsync(CategoryFilter filter)
    {
        filter.Page = Math.Max(1, filter.Page);
        filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);

        var (categories, totalRecords) = await repository.GetCategoriesAsync(filter);
        var res = categories.Select(v => new GetCategoryDto()
        {
            Id = v.Id,
            Name = v.Name
        }).ToList();
        return new PagedResponse<List<GetCategoryDto>>()
        {
            Data = res,
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(totalRecords / (double)filter.PageSize)
        };
    }
}