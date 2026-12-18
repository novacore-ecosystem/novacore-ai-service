namespace NovaCore.AI.Domain.Common;

internal static class Guard
{
    /// <summary>
    /// Trims a text that must have a value and fit a length
    /// </summary>
    /// <param name="value">Text</param>
    /// <param name="maxLength">Longest allowed length</param>
    /// <param name="name">Field name for the error</param>
    /// <returns>The trimmed text</returns>
    internal static string Required(
        string? value,
        int maxLength,
        string name)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw ExceptionFactory.RequiredField($"{name} cannot be empty.");

        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
            throw ExceptionFactory.ValueTooLarge($"{name} cannot exceed {maxLength} characters.");

        return trimmed;
    }

    /// <summary>
    /// Trims an optional text that must fit a length
    /// </summary>
    /// <param name="value">Text</param>
    /// <param name="maxLength">Longest allowed length</param>
    /// <param name="name">Field name for the error</param>
    /// <returns>The trimmed text, empty when there is none</returns>
    internal static string Optional(
        string? value,
        int maxLength,
        string name)
    {
        var trimmed = value?.Trim() ?? string.Empty;
        if (trimmed.Length > maxLength)
            throw ExceptionFactory.ValueTooLarge($"{name} cannot exceed {maxLength} characters.");

        return trimmed;
    }
}
