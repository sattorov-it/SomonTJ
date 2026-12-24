using Application.DTOs;
using Domain.Models;

namespace Application.Mappers;

public static class CategoryMapper
{
    public static GetCategoryDto ToDto(this Categories model)
    {
        return new GetCategoryDto()
        {
            Id = model.Id,
            Name = model.Name
        };
    }
}
