using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class CreateAdvertisementDto
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = null!;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [Range(0, 1000000)]
    public decimal Price { get; set; }

    // 0 = текущий пользователь
    public int UserId { get; set; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    [Range(1, int.MaxValue)]
    public int CityId { get; set; }
}