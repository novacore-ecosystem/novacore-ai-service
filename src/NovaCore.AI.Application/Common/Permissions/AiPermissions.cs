namespace NovaCore.AI.Application.Common.Permissions;

/// <summary>
/// Permission keys of this service
/// </summary>
public static class AiPermissions
{
    public static class Model
    {
        /// <summary>Read the model catalog and platform defaults</summary>
        public const string View = "ai-service:models:view";
        /// <summary>Change</summary>
        public const string Update = "ai-service:models:update";
    }

    public static class Config
    {
        /// <summary>Read tenant model configuration</summary>
        public const string View = "ai-service:configs:view";
        /// <summary>Change</summary>
        public const string Update = "ai-service:configs:update";
        /// <summary>Delete</summary>
        public const string Delete = "ai-service:configs:delete";
    }

    public static class Execution
    {
        /// <summary>Resolve a model and run AI requests</summary>
        public const string Execute = "ai-service:executions:execute";
    }

    public static class Context
    {
        /// <summary>Browse and download context resources</summary>
        public const string View = "ai-service:contexts:view";
        /// <summary>Create</summary>
        public const string Create = "ai-service:contexts:create";
        /// <summary>Change</summary>
        public const string Update = "ai-service:contexts:update";
        /// <summary>Delete</summary>
        public const string Delete = "ai-service:contexts:delete";
    }

    public static class Package
    {
        /// <summary>Read own packages and imports</summary>
        public const string View = "ai-service:packages:view";
        /// <summary>Create</summary>
        public const string Create = "ai-service:packages:create";
        /// <summary>Change</summary>
        public const string Update = "ai-service:packages:update";
        /// <summary>Delete</summary>
        public const string Delete = "ai-service:packages:delete";
        /// <summary>Publish and withdraw</summary>
        public const string Publish = "ai-service:packages:publish";
        /// <summary>Import</summary>
        public const string Import = "ai-service:packages:import";
    }

    public static class Marketplace
    {
        /// <summary>Browse the shared catalog</summary>
        public const string Browse = "ai-service:marketplaces:browse";
        /// <summary>Request access and review requests for own packages</summary>
        public const string Share = "ai-service:marketplaces:share";
    }
}
