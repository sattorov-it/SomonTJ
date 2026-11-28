using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models;

[Table("Users")]
public class Users
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string Email { get; set; } = null!;

    [Required]
    [MaxLength(20)]
    public string Phone { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string Password { get; set; } = null!;

    [ForeignKey("City")]
    public int CityId { get; set; }

    public Cities City { get; set; } = null!;

    public List<Advertisements> Advertisements { get; set; } = new();

    public List<Favorites> Favorites { get; set; } = new();

    public List<Search> Searches { get; set; } = new();
}