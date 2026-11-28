namespace Domain.Filters;

public class SearchFilter
{
    public int? UserId { get; set; }

    public string? Query { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}