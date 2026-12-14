namespace DomCoreERP.Core.Extensions;

public static class SearchPattern
{
    /// <summary>
    /// Builds a "contains" pattern for PostgreSQL ILIKE and escapes LIKE wildcards
    /// so user input '%' and '_' are matched literally.
    /// Use as: EF.Functions.ILike(column, SearchPattern.Contains(term), "\\")
    /// </summary>
    public static string Contains(string term)
    {
        var escaped = term
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_");
        return $"%{escaped}%";
    }
}