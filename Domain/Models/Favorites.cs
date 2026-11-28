using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models;

public class Favorites
{
    [Key]
    public int Id { get; set; }

    [ForeignKey("User")]
    public int UserId { get; set; }

    public Users User { get; set; } = null!;

    [ForeignKey("Advertisement")]
    public int AdvertisementId { get; set; }

    public Advertisements Advertisement { get; set; } = null!;
}