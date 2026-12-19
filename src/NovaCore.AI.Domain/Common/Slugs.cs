namespace NovaCore.AI.Domain.Common;

internal static class Slugs
{
    /// <summary>
    /// Lowers and trims a key, rejecting characters outside a-z, 0-9, dash, dot and underscore
    /// </summary>
    /// <param name="value">Key</param>
    /// <param name="name">Field name for the error</param>
    /// <returns>The normalized key</returns>
    internal static string Key(
        string? value,
        string name)
    {
        var key = Guard.Required(
            value,
            100,
            name).ToLowerInvariant();
        var isValid = key.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '.' or '_');
        if (!isValid)
            throw ExceptionFactory.InvalidState($"{name} may only use letters, digits, '-', '.' and '_'.");

        return key;
    }
}
