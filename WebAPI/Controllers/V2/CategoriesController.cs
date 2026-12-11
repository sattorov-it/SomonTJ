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
public class CategoriesController(ICategoryService categoryService) : ControllerBase
{
    private ICategoryService service = categoryService;

    [HttpGet]
    public async Task<PagedResponse<List<GetCategoryDto>>> GetCategories([FromQuery] CategoryFilter filter)
    {
        return await service.GetCategoriesAsync(filter);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<GetCategoryDto>> GetCategory(int id)
    {
        return await service.GetCategoryAsync(id);
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPost]
    public async Task<ApiResponse<bool>> AddCategory(CreateCategoryDto dto)
    {
        return await service.AddCategoryAsync(dto);
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPut]
    public async Task<ApiResponse<bool>> UpdateCategory(UpdateCategoryDto dto)
    {
        return await service.UpdateCategoryAsync(dto);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete]
    public async Task<ApiResponse<bool>> DeleteCategory(int id)
    {
        return await service.DeleteCategoryAsync(id);
    }
}