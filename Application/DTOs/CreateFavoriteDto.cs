using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class CreateFavoriteDto
{
    [Range(1, int.MaxValue)]
    public int UserId { get; set; }

    [Range(1, int.MaxValue)]
    public int AdvertisementId { get; set; }
}