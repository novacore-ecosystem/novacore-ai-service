namespace NovaCore.AI.Infrastructure.Jobs;

public sealed class JobSettings
{
    /// <summary>Configuration section name</summary>
    public const string Section = "Jobs";

    /// <summary>Whether scheduled work runs in this instance</summary>
    public bool Enabled { get; set; } = true;
    /// <summary>Time between purge runs</summary>
    public TimeSpan PurgeInterval { get; set; } = TimeSpan.FromMinutes(5);
}
