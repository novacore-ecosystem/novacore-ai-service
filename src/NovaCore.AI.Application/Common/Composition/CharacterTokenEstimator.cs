namespace NovaCore.AI.Application.Common.Composition;

/// <summary>
/// Four characters per token, rounded up
/// </summary>
public sealed class CharacterTokenEstimator : ITokenEstimator
{
    public int Estimate(string text)
        => (text.Length + 3) / 4;
}
