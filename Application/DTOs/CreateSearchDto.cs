using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class CreateSearchDto
{
    [Required]
    [MaxLength(200)]
    public string Query { get; set; } = null!;

    // 0 = текущий пользователь
    public int UserId { get; set; }
}