using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class UpdateUserDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = null!;

    [Required]
    [EmailAddress]
    [MaxLength(100)]
    public string Email { get; set; } = null!;

    [Required]
    [MaxLength(20)]
    public string Phone { get; set; } = null!;

    [Range(1, int.MaxValue)]
    public int CityId { get; set; }
}