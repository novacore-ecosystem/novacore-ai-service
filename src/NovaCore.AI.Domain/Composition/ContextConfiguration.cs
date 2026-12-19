namespace NovaCore.AI.Domain.Composition;

/// <summary>
/// A reusable, ordered set of selection rules
/// </summary>
public sealed class ContextConfiguration : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Most rules in one configuration</summary>
    public const int MaxSelectors = 50;

    /// <summary>Unique display name</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>What the configuration is for</summary>
    public string Description { get; private set; } = string.Empty;
    /// <summary>Rules in composition order</summary>
    public List<ContextSelector> Selectors { get; private set; } = [];
    /// <summary>Bumped on every change, part of cache keys</summary>
    public int Version { get; private set; } = 1;

    private ContextConfiguration()
    {
    }

    /// <summary>
    /// Creates a configuration
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="description">Description</param>
    /// <param name="selectors">Rules</param>
    /// <returns>The configuration</returns>
    public static ContextConfiguration Create(
        string name,
        string? description,
        IEnumerable<ContextSelector> selectors)
    {
        var configuration = new ContextConfiguration
        {
            Id = Guid.CreateVersion7(),
        };
        configuration.Replace(
            name,
            description,
            selectors);
        configuration.Version = 1;

        return configuration;
    }

    /// <summary>
    /// Replaces name, description and rules
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="description">Description</param>
    /// <param name="selectors">Rules</param>
    public void Replace(
        string name,
        string? description,
        IEnumerable<ContextSelector> selectors)
    {
        var rules = selectors.ToList();
        if (rules.Count > MaxSelectors)
            throw ExceptionFactory.ValueTooLarge($"A configuration takes at most {MaxSelectors} rules.");

        foreach (var rule in rules)
            rule.Validate();

        Name = Guard.Required(
            name,
            200,
            "Name");
        Description = Guard.Optional(
            description,
            1000,
            "Description");
        Selectors = rules;
        Version++;
        Touch();
    }
}
