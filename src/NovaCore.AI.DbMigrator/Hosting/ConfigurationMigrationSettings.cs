using Microsoft.Extensions.Configuration;

using NovaCore.BuildingBlock.Migration.Processors;
using NovaCore.BuildingBlock.Migration.Seeders;
using NovaCore.BuildingBlock.Migration.Settings;

namespace NovaCore.AI.DbMigrator.Hosting;

/// <summary>
/// Reads seeder and processor settings from the "Seeders" section
/// </summary>
public sealed class ConfigurationMigrationSettings(
    IConfiguration configuration) : IMigrationSettings
{
    private const string _section = "Seeders";
    private const string _processors = "processors";

    public TOptions? GetSeeder<TOptions>(string seederName)
        where TOptions : SeederOptions
        => configuration.GetSection($"{_section}:{seederName}").Get<TOptions>();

    public TOptions? GetProcessor<TOptions>(
        string seederName,
        string processorName)
        where TOptions : ProcessorOptions
        => configuration
            .GetSection($"{_section}:{seederName}:{_processors}:{processorName}")
            .Get<TOptions>();
}
