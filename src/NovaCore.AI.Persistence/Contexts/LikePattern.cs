namespace NovaCore.AI.Persistence.Contexts;

public static class LikePattern
{
    /// <summary>
    /// Escapes the characters that act as wildcards in LIKE
    /// </summary>
    /// <param name="text">Search text</param>
    /// <returns>The escaped text</returns>
    public static string Escape(string text)
        => text
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_");
}
