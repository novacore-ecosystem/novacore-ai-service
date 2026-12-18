using System.Text.RegularExpressions;

namespace NovaCore.AI.UnitTests.Architecture;

public sealed partial class EndpointConventionTests
{
    private const string _adminPrefix = "/admin";

    private static readonly EndpointFile[] _endpoints = ReadEndpoints();

    [Fact]
    public void Endpoints_ExistInTheSource()
        => _endpoints.ShouldNotBeEmpty();

    [Fact]
    public void AdminRoutes_RequirePermissionsAndSitInAnAdminFolder()
    {
        var broken = _endpoints
            .Where(x => x.IsAdminRoute)
            .Where(x => !x.RequiresPermissions || !x.IsInAdminFolder)
            .Select(x => x.Path)
            .ToArray();

        broken.ShouldBeEmpty();
    }

    [Fact]
    public void PermissionProtectedRoutes_AreUnderAdmin()
    {
        var broken = _endpoints
            .Where(x => x.RequiresPermissions)
            .Where(x => !x.IsAdminRoute)
            .Select(x => x.Path)
            .ToArray();

        broken.ShouldBeEmpty();
    }

    [Fact]
    public void AnonymousRoutes_AreNotUnderAdmin()
    {
        var broken = _endpoints
            .Where(x => x.IsAnonymous)
            .Where(x => x.IsAdminRoute)
            .Select(x => x.Path)
            .ToArray();

        broken.ShouldBeEmpty();
    }

    [Fact]
    public void AdminFolders_HoldOnlyAdminRoutes()
    {
        var broken = _endpoints
            .Where(x => x.IsInAdminFolder)
            .Where(x => !x.IsAdminRoute)
            .Select(x => x.Path)
            .ToArray();

        broken.ShouldBeEmpty();
    }

    private static EndpointFile[] ReadEndpoints()
    {
        var root = FindServiceRoot();
        var files = Directory
            .EnumerateFiles(
                Path.Combine(root, "src"),
                "*.cs",
                SearchOption.AllDirectories)
            .Where(x => x.Contains(
                Path.DirectorySeparatorChar + "Endpoints" + Path.DirectorySeparatorChar))
            .Where(x => !x.Contains(
                Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar))
            .Select(ReadFile)
            .OfType<EndpointFile>();

        return [.. files];
    }

    private static EndpointFile? ReadFile(string path)
    {
        var text = File.ReadAllText(path);
        var match = RouteRegex().Match(text);
        if (!match.Success) return null;

        var route = match.Groups[1].Value;
        var folder = Path.GetFileName(Path.GetDirectoryName(path));

        return new EndpointFile(
            path,
            route,
            folder == "Admin",
            text.Contains("RequirePermissions"),
            text.Contains("AllowAnonymous"));
    }

    private static string FindServiceRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && directory.GetFiles("*.slnx").Length == 0)
            directory = directory.Parent;

        return directory?.FullName
            ?? throw new DirectoryNotFoundException("Service root with a .slnx file was not found.");
    }

    [GeneratedRegex("app\\s*\\.Map(?:Get|Post|Put|Delete|Patch)\\(\\s*\"([^\"]+)\"")]
    private static partial Regex RouteRegex();

    private sealed record EndpointFile(
        string Path,
        string Route,
        bool IsInAdminFolder,
        bool RequiresPermissions,
        bool IsAnonymous)
    {
        public bool IsAdminRoute => Route == _adminPrefix || Route.StartsWith(
            _adminPrefix + "/",
            StringComparison.Ordinal);
    }
}
