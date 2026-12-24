namespace Infrastructure.Data;

internal static class SqlLike
{
    // шаблон "содержит" для ILIKE с экранированием служебных символов
    public static string Contains(string value)
    {
        var escaped = value.Trim()
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_");
        return $"%{escaped}%";
    }
}
