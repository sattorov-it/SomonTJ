namespace Domain.Filters;

public class UserFilter
{
    public string? FullName { get; set; }

    public string? Email { get; set; }

    public int? CityId { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}