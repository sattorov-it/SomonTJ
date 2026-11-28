using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class CreateCityDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;
}