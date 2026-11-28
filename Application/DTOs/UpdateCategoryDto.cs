using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class UpdateCategoryDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;
}