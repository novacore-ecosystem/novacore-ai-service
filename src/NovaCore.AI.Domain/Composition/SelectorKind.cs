namespace NovaCore.AI.Domain.Composition;

public enum SelectorKind
{
    /// <summary>Every active file of a folder</summary>
    Folder = 1,
    /// <summary>One file</summary>
    File = 2,
    /// <summary>Every active file of a category</summary>
    Category = 3,
    /// <summary>Every active file carrying a tag</summary>
    Tag = 4,
}
