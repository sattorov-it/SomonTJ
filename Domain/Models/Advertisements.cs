using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models;

public class Advertisements
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = null!;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [Range(0, 1000000)]
    public decimal Price { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey("User")]
    public int UserId { get; set; }

    public Users User { get; set; } = null!;

    [ForeignKey("Category")]
    public int CategoryId { get; set; }

    public Categories Category { get; set; } = null!;

    [ForeignKey("City")]
    public int CityId { get; set; }

    public Cities City { get; set; } = null!;

    public List<Favorites> Favorites { get; set; } = new();
}