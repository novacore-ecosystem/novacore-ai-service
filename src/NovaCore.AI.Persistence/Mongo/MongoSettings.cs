namespace NovaCore.AI.Persistence.Mongo;

public sealed class MongoSettings
{
    /// <summary>Configuration section name</summary>
    public const string Section = "Mongo";

    /// <summary>Shared host database name</summary>
    public string Database { get; set; } = "nova_core";
}
