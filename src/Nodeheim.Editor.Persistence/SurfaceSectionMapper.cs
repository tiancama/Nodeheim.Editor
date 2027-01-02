using Nodeheim.Editor.Domain;
using Nodeheim.Issues;
using Nodeheim.Persistence;
using static Nodeheim.Persistence.TreeElement;

namespace Nodeheim.Editor.Persistence;

/// <summary>
/// Represents the section mapper of <c>editor.surface</c>, which maps the section to a <see cref="Surface"/>.
/// </summary>
internal sealed class SurfaceSectionMapper : ISectionMapper<Surface>
{
    private const string DefaultsName = "defaults";
    private const string NodesName = "nodes";
    private const string NodeName = "node";
    private const string IdName = "id";
    private const string XName = "x";
    private const string YName = "y";
    private const string RadiusName = "radius";

    public SectionKey<Surface> SectionKey => EditorOwner.Surface;

    public ContentVersion? ContentVersion => new(0, 1);

    public Surface? Read(Section section, SectionIssues issues)
    {
        if (section.ContentVersion != ContentVersion)
        {
            issues.Add(EditorIssues.UnsupportedContentVersion, "Unsupported content version; the section is not read.");
            return null;
        }

        TreeElement content = section.Content;

        if (content.GetElement(NodesName) is not { } nodes)
        {
            issues.Add(EditorIssues.InvalidStructure, "Missing nodes; the section is not read.", content);
            return null;
        }

        Surface surface = ReadDefaults(content, issues);
        HashSet<Guid> readIds = [];

        foreach (TreeElement node in nodes.GetElements(NodeName) ?? [])
        {
            if (!TreeConvert.TryToGuid(node.GetValue(IdName), out Guid id))
            {
                issues.Add(EditorIssues.InvalidItem, "Invalid node ID; the node is left out.", node);
                continue;
            }

            if (!TryReadNumber(node, XName, out double x) || !TryReadNumber(node, YName, out double y))
            {
                issues.Add(EditorIssues.InvalidItem, "Invalid node position; the node is left out.", node);
                continue;
            }

            if (!readIds.Add(id))
            {
                issues.Add(EditorIssues.InvalidItem, "Duplicate node ID; the later node is left out.", node);
                continue;
            }

            double? radius = null;
            if (node.GetElement(RadiusName) is not null)
            {
                if (TryReadRadius(node, out double value))
                {
                    radius = value;
                }
                else
                {
                    issues.Add(EditorIssues.InvalidValue, "Invalid node radius; the default radius is used.", node);
                }
            }

            surface.SetNode(id, new SurfaceNode(new SurfacePosition(x, y), radius));
        }

        return surface;
    }

    public IEnumerable<TreeElement> Write(Surface model) =>
    [
        Branch(DefaultsName, Branch(NodeName, Leaf(RadiusName, TreeConvert.ToValue(model.DefaultNodeRadius)))),
        Branch(NodesName, Branches(NodeName, model.Nodes,
            pair => WriteNode(pair.Key, pair.Value))),
    ];

    private static IEnumerable<TreeElement> WriteNode(Guid id, SurfaceNode node)
    {
        yield return Leaf(IdName, TreeConvert.ToValue(id));
        yield return Leaf(XName, TreeConvert.ToValue(node.Position.X));
        yield return Leaf(YName, TreeConvert.ToValue(node.Position.Y));
        if (node.Radius is { } radius)
        {
            yield return Leaf(RadiusName, TreeConvert.ToValue(radius));
        }
    }

    private static Surface ReadDefaults(TreeElement content, SectionIssues issues)
    {
        TreeElement? defaults = content.GetElement(DefaultsName);
        TreeElement? defaultNode = defaults?.GetElement(NodeName);
        if (defaultNode is not null && TryReadRadius(defaultNode, out double radius))
        {
            return new Surface(radius);
        }

        TreeElement nearest = defaultNode?.GetElement(RadiusName) ?? defaultNode ?? defaults ?? content;
        issues.Add(EditorIssues.InvalidValue,
            "Missing or invalid default node radius; the program default is used.", nearest);
        return new Surface();
    }

    private static bool TryReadRadius(TreeElement element, out double radius) =>
        TryReadNumber(element, RadiusName, out radius) && radius > 0;

    private static bool TryReadNumber(TreeElement element, string name, out double value) =>
        TreeConvert.TryToNumber(element.GetValue(name), out value);
}
