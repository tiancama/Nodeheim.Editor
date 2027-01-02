using Nodeheim.Domain;
using Nodeheim.Editor.Domain;
using Nodeheim.Persistence;

namespace Nodeheim.Editor.Presentation;

/// <summary>
/// Represents an open document in the editor, with its surface and pointer interaction.
/// </summary>
public class DocumentViewModel
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DocumentViewModel"/> class.
    /// </summary>
    /// <param name="document">The document to edit; if it holds no graph or no surface, an empty one is attached to it.</param>
    /// <param name="surfaceSectionKey">The section key through which the surface is reached in the document.</param>
    public DocumentViewModel(NodeheimDocument document, SectionKey<Surface> surfaceSectionKey)
    {
        Document = document;

        if (!document.TryGet(EngineOwner.Graph, out Graph? graph))
        {
            graph = new Graph();
            document.Set(EngineOwner.Graph, graph);
        }

        if (!document.TryGet(surfaceSectionKey, out Surface? surface))
        {
            surface = new Surface();
            document.Set(surfaceSectionKey, surface);
        }

        Graph = graph;
        Surface = surface;
        ReconcileSurface();

        SurfaceViewModel = new(Graph, Surface);
        InteractionController = new(SurfaceViewModel);
    }

    /// <summary>
    /// Gets the surface view model that projects the graph for display and editing.
    /// </summary>
    public SurfaceViewModel SurfaceViewModel { get; }

    /// <summary>
    /// Gets the controller that interprets pointer input on the surface.
    /// </summary>
    public InteractionController InteractionController { get; }

    /// <summary>
    /// Gets the document that is edited and passed back when saving.
    /// </summary>
    internal NodeheimDocument Document { get; }

    /// <summary>
    /// Gets the graph that the document represents and the surface view model edits.
    /// </summary>
    internal Graph Graph { get; }

    /// <summary>
    /// Gets the editor's model of the surface, with a surface node for each node of the graph.
    /// </summary>
    internal Surface Surface { get; }

    /// <summary>
    /// Brings the surface in line with the graph: adds a surface node at the origin for each node without one and
    /// removes surface nodes whose node is not in the graph.
    /// </summary>
    private void ReconcileSurface()
    {
        HashSet<Guid> nodeIds = new();
        foreach (Node node in Graph.Nodes)
        {
            nodeIds.Add(node.Id);
            if (!Surface.TryGetNode(node.Id, out _))
            {
                Surface.SetNode(node.Id, new SurfaceNode(new SurfacePosition(0, 0)));
            }
        }

        foreach (Guid nodeId in Surface.Nodes.Keys.ToList())
        {
            if (!nodeIds.Contains(nodeId))
            {
                Surface.RemoveNode(nodeId);
            }
        }
    }
}
