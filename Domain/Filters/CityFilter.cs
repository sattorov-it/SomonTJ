namespace Domain.Filters;

public class CityFilter
{
    public string? Name { get; set; }

    public bool? HasAdvertisements { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}