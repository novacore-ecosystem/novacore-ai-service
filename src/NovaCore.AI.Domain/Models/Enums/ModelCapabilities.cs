namespace NovaCore.AI.Domain.Models.Enums;

[Flags]
public enum ModelCapabilities
{
    None = 0,
    /// <summary>Text chat completion</summary>
    Chat = 1,
    /// <summary>Reads images</summary>
    Vision = 2,
    /// <summary>Calls tools</summary>
    ToolUse = 4,
    /// <summary>Returns structured JSON on request</summary>
    JsonOutput = 8,
    /// <summary>Streams partial output</summary>
    Streaming = 16,
    /// <summary>Creates embeddings</summary>
    Embeddings = 32,
}
