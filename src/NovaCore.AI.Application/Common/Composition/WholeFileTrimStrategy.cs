namespace NovaCore.AI.Application.Common.Composition;

/// <summary>
/// Keeps files in order while they fit; a file that does not fit is left out whole and later smaller files may still fit
/// </summary>
public sealed class WholeFileTrimStrategy : IContextTrimStrategy
{
    public IReadOnlyList<TrimDecision> Decide(
        IReadOnlyList<TrimCandidate> candidates,
        int budget)
    {
        var used = 0;
        var decisions = new List<TrimDecision>();
        foreach (var candidate in candidates)
        {
            var fits = used + candidate.Tokens <= budget;
            if (fits) used += candidate.Tokens;

            decisions.Add(new TrimDecision(
                candidate.FileId,
                fits,
                fits ? null : "over budget"));
        }

        return decisions;
    }
}
