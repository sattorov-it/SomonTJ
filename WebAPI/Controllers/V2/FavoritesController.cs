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
public class FavoritesController(IFavoriteService favoriteService) : ControllerBase
{
    private IFavoriteService service = favoriteService;

    [HttpGet]
    public async Task<PagedResponse<List<GetFavoriteDto>>> GetFavorites([FromQuery] FavoriteFilter filter)
    {
        return await service.GetFavoritesAsync(filter);
    }

    [HttpPost]
    public async Task<ApiResponse<bool>> AddFavorite(CreateFavoriteDto dto)
    {
        return await service.AddFavoriteAsync(dto);
    }

    [HttpDelete]
    public async Task<ApiResponse<bool>> DeleteFavorite(int id)
    {
        return await service.DeleteFavoriteAsync(id);
    }
}