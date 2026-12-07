using Nodeheim.Editor.Domain;
using Nodeheim.Issues;
using Nodeheim.Persistence.Documents;
using static Nodeheim.Persistence.Documents.TreeElement;

namespace Nodeheim.Editor.Persistence;

/// <summary>
/// Represents the section mapper of <c>editor.surface</c>, which maps the section to a <see cref="Surface"/>.
/// </summary>
internal sealed class SurfaceSectionMapper : ISectionMapper<Surface>
{
    private const string SurfaceName = "surface";
    private const string DefaultsName = "defaults";
    private const string NodesName = "nodes";
    private const string NodeName = "node";
    private const string IdName = "id";
    private const string XName = "x";
    private const string YName = "y";
    private const string RadiusName = "radius";

    public SectionType<Surface> SectionType => EditorOwner.Surface;

    public ContentVersion ContentVersion => new(0, 1);

    public Surface? Read(DocumentSection? section, IIssueCollector issues)
    {
        if (section is null)
            return new Surface();

        TreeElement content = section.Content;
        TreeElement defaultNode = content.GetElement(DefaultsName)!.GetElement(NodeName)!;
        Surface surface = new(ReadNumber(defaultNode, RadiusName));

        foreach (TreeElement node in content.GetElement(NodesName)!.GetElements(NodeName)!)
        {
            TreeConvert.TryToGuid(node.GetValue(IdName), out Guid id);
            SurfacePosition position = new(ReadNumber(node, XName), ReadNumber(node, YName));
            double? radius = node.GetElement(RadiusName) is null ? null : ReadNumber(node, RadiusName);
            surface.SetNode(id, new SurfaceNode(position, radius));
        }

        return surface;
    }

    public TreeElement Write(Surface model) =>
        Branch(SurfaceName,
            Branch(DefaultsName, Branch(NodeName, Leaf(RadiusName, TreeConvert.ToValue(model.DefaultNodeRadius)))),
            Branch(NodesName, Branches(NodeName, model.Nodes.OrderBy(pair => pair.Key),
                pair => WriteNode(pair.Key, pair.Value))));

    private static IEnumerable<TreeElement> WriteNode(Guid id, SurfaceNode node)
    {
        yield return Leaf(IdName, TreeConvert.ToValue(id));
        yield return Leaf(XName, TreeConvert.ToValue(node.Position.X));
        yield return Leaf(YName, TreeConvert.ToValue(node.Position.Y));
        if (node.Radius is { } radius)
            yield return Leaf(RadiusName, TreeConvert.ToValue(radius));
    }

    private static double ReadNumber(TreeElement element, string name)
    {
        TreeConvert.TryToNumber(element.GetValue(name), out double value);
        return value;
    }
}
