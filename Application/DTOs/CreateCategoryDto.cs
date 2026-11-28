using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class CreateCategoryDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;
}