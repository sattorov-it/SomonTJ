namespace Domain.Models;

public class Report
{
    public int Id { get; set; }
    public DateTime GeneratedAt { get; set; }
    public string Summary { get; set; } = string.Empty;
}