namespace NovaCore.AI.Domain.Packages;

/// <summary>
/// A major.minor.patch number with ordering
/// </summary>
public readonly record struct PackageVersionNumber(
    int Major,
    int Minor,
    int Patch) : IComparable<PackageVersionNumber>
{
    /// <summary>
    /// Reads a number such as 1.2.0
    /// </summary>
    /// <param name="text">Text</param>
    /// <returns>The number</returns>
    public static PackageVersionNumber Parse(string? text)
    {
        var parts = (text ?? string.Empty).Trim().Split('.');
        var isValid = parts.Length == 3
            && parts.All(x => x.Length is > 0 and <= 6 && x.All(char.IsAsciiDigit));
        if (!isValid)
            throw ExceptionFactory.InvalidState("Version must look like 1.2.3.");

        return new PackageVersionNumber(
            int.Parse(parts[0]),
            int.Parse(parts[1]),
            int.Parse(parts[2]));
    }

    /// <summary>
    /// Reads a number without throwing
    /// </summary>
    /// <param name="text">Text</param>
    /// <param name="number">The number when valid</param>
    /// <returns>True when valid</returns>
    public static bool TryParse(
        string? text,
        out PackageVersionNumber number)
    {
        try
        {
            number = Parse(text);
            return true;
        }
        catch (Exception)
        {
            number = default;
            return false;
        }
    }

    public int CompareTo(PackageVersionNumber other)
    {
        var major = Major.CompareTo(other.Major);
        if (major != 0) return major;

        var minor = Minor.CompareTo(other.Minor);
        return minor != 0 ? minor : Patch.CompareTo(other.Patch);
    }

    public override string ToString()
        => $"{Major}.{Minor}.{Patch}";
}
