using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models;

public class Search
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Query { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey("User")]
    public int UserId { get; set; }

    public Users User { get; set; } = null!;
}