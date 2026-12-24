using Application.DTOs;
using Domain.Models;

namespace Application.Mappers;

public static class SearchMapper
{
    public static GetSearchDto ToDto(this Search model)
    {
        return new GetSearchDto()
        {
            Id = model.Id,
            Query = model.Query,
            CreatedAt = model.CreatedAt,
            UserId = model.UserId
        };
    }
}
