using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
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

    [HttpPost]
    public async Task<ApiResponse<bool>> AddCity(CreateCityDto dto)
    {
        return await service.AddCityAsync(dto);
    }

    [HttpPut]
    public async Task<ApiResponse<bool>> UpdateCity(UpdateCityDto dto)
    {
        return await service.UpdateCityAsync(dto);
    }

    [HttpDelete]
    public async Task<ApiResponse<bool>> DeleteCity(int id)
    {
        return await service.DeleteCityAsync(id);
    }
}