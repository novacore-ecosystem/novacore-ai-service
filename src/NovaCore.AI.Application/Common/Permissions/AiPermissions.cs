namespace NovaCore.AI.Application.Common.Permissions;

/// <summary>
/// Permission keys of this service
/// </summary>
public static class AiPermissions
{
    public static class Model
    {
        /// <summary>Read the model catalog and platform defaults</summary>
        public const string View = "ai-model:view";
        /// <summary>Change the model catalog and platform defaults</summary>
        public const string Manage = "ai-model:manage";
    }

    public static class Config
    {
        /// <summary>Read tenant model configuration</summary>
        public const string View = "ai-config:view";
        /// <summary>Change tenant model configuration and credentials</summary>
        public const string Manage = "ai-config:manage";
    }

    public static class Execution
    {
        /// <summary>Resolve a model and run AI requests</summary>
        public const string Execute = "ai:execute";
    }

    public static class Context
    {
        /// <summary>Browse and download context resources</summary>
        public const string View = "ai-context:view";
        /// <summary>Change folders, files, tags and assignments</summary>
        public const string Manage = "ai-context:manage";
    }

    public static class Package
    {
        /// <summary>Read own packages and imports</summary>
        public const string View = "ai-package:view";
        /// <summary>Create, version, publish and import packages</summary>
        public const string Manage = "ai-package:manage";
    }

    public static class Marketplace
    {
        /// <summary>Browse the shared catalog</summary>
        public const string Browse = "ai-marketplace:browse";
        /// <summary>Request access and review requests for own packages</summary>
        public const string Share = "ai-marketplace:share";
    }
}
