using Nodeheim.Editor.Domain;
using Nodeheim.Persistence.Documents;

namespace Nodeheim.Editor.Persistence;

/// <summary>
/// Represents the owner <c>editor</c>.
/// </summary>
public sealed class EditorOwner : IOwner
{
    private const string OwnerName = "editor";

    /// <summary>
    /// Gets the section type <c>editor.surface</c>.
    /// </summary>
    public static SectionType<Surface> Surface { get; } = new(OwnerName, "surface");

    /// <inheritdoc/>
    public string Name => OwnerName;

    /// <inheritdoc/>
    public void RegisterMappers(IMapperRegistration registration) =>
        registration.Add(new SurfaceSectionMapper());
}
