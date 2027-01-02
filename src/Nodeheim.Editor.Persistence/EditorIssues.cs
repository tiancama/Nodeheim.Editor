using Nodeheim.Issues;

namespace Nodeheim.Editor.Persistence;

/// <summary>
/// Provides the issue definitions of the editor.
/// </summary>
internal static class EditorIssues
{
    /// <summary>
    /// Gets the issue that the content version of a section is missing, invalid or not supported.
    /// </summary>
    public static IssueDefinition UnsupportedContentVersion { get; } =
        new(EditorOwner.Surface.Name, "unsupportedContentVersion", IssueKind.Rejection);

    /// <summary>
    /// Gets the issue that the structure of a section's content is invalid.
    /// </summary>
    public static IssueDefinition InvalidStructure { get; } =
        new(EditorOwner.Surface.Name, "invalidStructure", IssueKind.Rejection);

    /// <summary>
    /// Gets the issue that an item of a section's content is invalid and left out.
    /// </summary>
    public static IssueDefinition InvalidItem { get; } =
        new(EditorOwner.Surface.Name, "invalidItem", IssueKind.Discrepancy);

    /// <summary>
    /// Gets the issue that a value of a section's content is invalid and replaced or left out.
    /// </summary>
    public static IssueDefinition InvalidValue { get; } =
        new(EditorOwner.Surface.Name, "invalidValue", IssueKind.Discrepancy);
}
