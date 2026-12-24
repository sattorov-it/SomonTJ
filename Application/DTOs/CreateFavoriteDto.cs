using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class CreateFavoriteDto
{
    // 0 = текущий пользователь
    public int UserId { get; set; }

    [Range(1, int.MaxValue)]
    public int AdvertisementId { get; set; }
}