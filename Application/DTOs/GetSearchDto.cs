namespace Application.DTOs;

public class GetSearchDto
{
    public int Id { get; set; }
    public string Query { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public int UserId { get; set; }
}