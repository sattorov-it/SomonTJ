using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class CreateSearchDto
{
    [Required]
    [MaxLength(200)]
    public string Query { get; set; } = null!;

    [Range(1, int.MaxValue)]
    public int UserId { get; set; }
}