namespace NovaCore.AI.Domain.Composition;

/// <summary>
/// Links an application feature to a configuration; nothing is active until this exists
/// </summary>
public sealed class ContextAssignment : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Feature value that covers every feature of an application</summary>
    public const string AnyFeature = "*";

    /// <summary>Application or module key</summary>
    public string Application { get; private set; } = string.Empty;
    /// <summary>Feature key, or the any-feature value</summary>
    public string Feature { get; private set; } = string.Empty;
    /// <summary>Configuration used</summary>
    public Guid ConfigurationId { get; private set; }
    /// <summary>Token budget of the composed context, null for the default</summary>
    public int? MaxTokens { get; private set; }
    /// <summary>Whether the assignment is used</summary>
    public bool IsActive { get; private set; }

    private ContextAssignment()
    {
    }

    /// <summary>
    /// Creates an active assignment
    /// </summary>
    /// <param name="application">Application key</param>
    /// <param name="feature">Feature key</param>
    /// <param name="configurationId">Configuration</param>
    /// <param name="maxTokens">Token budget</param>
    /// <returns>The assignment</returns>
    public static ContextAssignment Create(
        string application,
        string feature,
        Guid configurationId,
        int? maxTokens)
    {
        var assignment = new ContextAssignment
        {
            Id = Guid.CreateVersion7(),
            Application = Slugs.Key(application, "Application"),
            Feature = feature.Trim() == AnyFeature ? AnyFeature : Slugs.Key(feature, "Feature"),
        };
        assignment.Change(
            configurationId,
            maxTokens,
            true);

        return assignment;
    }

    /// <summary>
    /// Changes the configuration, budget and state
    /// </summary>
    /// <param name="configurationId">Configuration</param>
    /// <param name="maxTokens">Token budget</param>
    /// <param name="isActive">Whether it is used</param>
    public void Change(
        Guid configurationId,
        int? maxTokens,
        bool isActive)
    {
        if (maxTokens is <= 0)
            throw ExceptionFactory.ValueTooSmall("Token budget must be positive.");

        ConfigurationId = configurationId;
        MaxTokens = maxTokens;
        IsActive = isActive;
        Touch();
    }
}
