namespace NovaCore.AI.Application.Abstractions.Composition;

public interface IContextComposer
{
    /// <summary>
    /// Builds the effective context of an application feature; null when nothing is assigned
    /// </summary>
    /// <param name="application">Application key</param>
    /// <param name="feature">Feature key</param>
    /// <param name="maxTokens">Budget override</param>
    /// <returns>The composed context, or null</returns>
    Task<ComposedContext?> ComposeAsync(
        string application,
        string feature,
        int? maxTokens = null,
        CancellationToken ct = default);
}

public sealed record ContextSegment(
    Guid FileId,
    string Name,
    string Path,
    int Version,
    int Tokens,
    bool Included,
    string? Reason);

public sealed record ComposedContext(
    string Text,
    int TotalTokens,
    int Budget,
    bool Truncated,
    List<ContextSegment> Segments,
    string CacheKey,
    bool FromCache);

/// <summary>
/// Counts tokens of a text; a rough estimate is enough to respect a budget
/// </summary>
public interface ITokenEstimator
{
    /// <summary>
    /// Estimates tokens of a text
    /// </summary>
    /// <param name="text">Text</param>
    /// <returns>The estimate</returns>
    int Estimate(string text);
}

/// <summary>
/// Decides which candidates fit a budget; the place to add prioritization or truncation later
/// </summary>
public interface IContextTrimStrategy
{
    /// <summary>
    /// Marks each candidate as included or not
    /// </summary>
    /// <param name="candidates">Candidates in composition order</param>
    /// <param name="budget">Token budget</param>
    /// <returns>The decisions in the same order</returns>
    IReadOnlyList<TrimDecision> Decide(
        IReadOnlyList<TrimCandidate> candidates,
        int budget);
}

public sealed record TrimCandidate(
    Guid FileId,
    int Tokens);

public sealed record TrimDecision(
    Guid FileId,
    bool Included,
    string? Reason);
