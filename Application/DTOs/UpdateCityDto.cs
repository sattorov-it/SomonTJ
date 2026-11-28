using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class UpdateCityDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;
}