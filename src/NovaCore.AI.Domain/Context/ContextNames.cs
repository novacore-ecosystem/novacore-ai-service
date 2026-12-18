namespace NovaCore.AI.Domain.Context;

public static class ContextNames
{
    /// <summary>Longest folder or file name</summary>
    public const int MaxLength = 200;
    /// <summary>Most tags on one file</summary>
    public const int MaxTags = 20;

    /// <summary>
    /// Trims a folder or file name and rejects anything that could act as a path
    /// </summary>
    /// <param name="value">Name</param>
    /// <param name="field">Field name for the error</param>
    /// <returns>The trimmed name</returns>
    public static string Validate(
        string? value,
        string field)
    {
        var name = Guard.Required(
            value,
            MaxLength,
            field);
        var hasSeparator = name.AsSpan().IndexOfAny('/', '\\') >= 0;
        var hasControl = name.Any(char.IsControl);
        var isDots = name is "." or "..";
        if (hasSeparator || hasControl || isDots)
            throw ExceptionFactory.InvalidState($"{field} contains characters that are not allowed.");

        return name;
    }

    /// <summary>
    /// Lowers, trims and de-duplicates tags
    /// </summary>
    /// <param name="tags">Tags</param>
    /// <returns>The normalized tags</returns>
    public static List<string> NormalizeTags(IEnumerable<string>? tags)
    {
        var items = (tags ?? [])
            .Select(x => x.Trim().ToLowerInvariant())
            .Where(x => x.Length > 0)
            .Distinct()
            .ToList();
        if (items.Count > MaxTags)
            throw ExceptionFactory.ValueTooLarge($"A file takes at most {MaxTags} tags.");

        var tooLong = items.Any(x => x.Length > 50);
        if (tooLong)
            throw ExceptionFactory.ValueTooLarge("A tag takes at most 50 characters.");

        return items;
    }
}
