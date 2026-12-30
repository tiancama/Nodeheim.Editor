using Nodeheim.Editor.Domain;
using Nodeheim.Persistence;

namespace Nodeheim.Editor.Persistence;

/// <summary>
/// Represents the owner <c>editor</c>.
/// </summary>
public sealed class EditorOwner : ISectionOwner
{
    private const string OwnerName = "editor";

    /// <summary>
    /// Gets the section key <c>editor.surface</c>.
    /// </summary>
    public static SectionKey<Surface> Surface { get; } = new(OwnerName, "surface");

    /// <inheritdoc/>
    public string Name => OwnerName;

    /// <inheritdoc/>
    public void RegisterMappers(IMapperRegistration registration) =>
        registration.Add(new SurfaceSectionMapper());
}
