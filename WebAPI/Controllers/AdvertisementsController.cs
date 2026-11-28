using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdvertisementsController(IAdvertisementService advertisementService) : ControllerBase
{
    private IAdvertisementService service = advertisementService;

    [HttpGet]
    public async Task<PagedResponse<List<GetAdvertisementDto>>> GetAdvertisements([FromQuery] AdvertisementFilter filter)
    {
        return await service.GetAdvertisementsAsync(filter);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<GetAdvertisementDto>> GetAdvertisement(int id)
    {
        return await service.GetAdvertisementAsync(id);
    }

    [HttpPost]
    public async Task<ApiResponse<bool>> AddAdvertisement(CreateAdvertisementDto dto)
    {
        return await service.AddAdvertisementAsync(dto);
    }

    [HttpPut]
    public async Task<ApiResponse<bool>> UpdateAdvertisement(UpdateAdvertisementDto dto)
    {
        return await service.UpdateAdvertisementAsync(dto);
    }

    [HttpDelete]
    public async Task<ApiResponse<bool>> DeleteAdvertisement(int id)
    {
        return await service.DeleteAdvertisementAsync(id);
    }
    [HttpGet("latest")]
    public async Task<ApiResponse<List<GetAdvertisementDto>>> GetLatestAdvertisements([FromQuery] int top = 10)
    {
        return await service.GetLatestAdvertisementsAsync(top);
    }
    [HttpGet("most-favorited")]
    public async Task<ApiResponse<List<GetAdvertisementDto>>> GetMostFavoritedAdvertisements([FromQuery] int top = 10)
    {
        return await service.GetMostFavoritedAdvertisementsAsync(top);
    }
}