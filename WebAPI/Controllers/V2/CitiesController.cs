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
public class CitiesController(ICityService cityService) : ControllerBase
{
    private ICityService service = cityService;

    [HttpGet]
    public async Task<PagedResponse<List<GetCityDto>>> GetCities([FromQuery] CityFilter filter)
    {
        return await service.GetCitiesAsync(filter);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<GetCityDto>> GetCity(int id)
    {
        return await service.GetCityAsync(id);
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPost]
    public async Task<ApiResponse<bool>> AddCity(CreateCityDto dto)
    {
        return await service.AddCityAsync(dto);
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPut]
    public async Task<ApiResponse<bool>> UpdateCity(UpdateCityDto dto)
    {
        return await service.UpdateCityAsync(dto);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete]
    public async Task<ApiResponse<bool>> DeleteCity(int id)
    {
        return await service.DeleteCityAsync(id);
    }
}