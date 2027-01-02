using System.ComponentModel;
using System.Runtime.CompilerServices;
using Nodeheim.Domain;
using Nodeheim.Editor.Domain;

namespace Nodeheim.Editor.Presentation;

/// <summary>
/// Represents a node on the editor surface, wrapping a <see cref="Node"/> and projecting its surface node in the
/// <see cref="Surface"/>.
/// </summary>
public class NodeViewModel : INotifyPropertyChanged
{
    private readonly Surface _surface;
    private readonly ISurfaceOperations _operations;

    /// <summary>
    /// Initializes a new instance of the <see cref="NodeViewModel"/> class.
    /// </summary>
    /// <param name="model">The node to wrap.</param>
    /// <param name="surface">The surface that holds the node's surface node.</param>
    /// <param name="operations">
    /// The operations through which the node's position is changed and its selection is read.
    /// </param>
    public NodeViewModel(Node model, Surface surface, ISurfaceOperations operations)
    {
        Model = model;
        _surface = surface;
        _operations = operations;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Gets the identifier of the wrapped node.
    /// </summary>
    public Guid Id => Model.Id;

    /// <summary>
    /// Gets or sets the horizontal coordinate of the node's center.
    /// </summary>
    /// <remarks>
    /// The setter does not store the value; it moves the node through
    /// <see cref="ISurfaceOperations.MoveNode"/>, which changes the surface and notifies this view model.
    /// </remarks>
    public double X
    {
        get => SurfaceNode.Position.X;
        set => _operations.MoveNode(this, new SurfacePosition(value, Y));
    }

    /// <summary>
    /// Gets or sets the vertical coordinate of the node's center.
    /// </summary>
    /// <remarks>
    /// The setter does not store the value; it moves the node through
    /// <see cref="ISurfaceOperations.MoveNode"/>, which changes the surface and notifies this view model.
    /// </remarks>
    public double Y
    {
        get => SurfaceNode.Position.Y;
        set => _operations.MoveNode(this, new SurfacePosition(X, value));
    }

    /// <summary>
    /// Gets the radius of the node: its own radius if it has one; otherwise, the surface's default.
    /// </summary>
    public double Radius => SurfaceNode.Radius ?? _surface.DefaultNodeRadius;

    /// <summary>
    /// Gets a value indicating whether the node is part of the current selection.
    /// </summary>
    /// <remarks>
    /// Stores nothing; it reads the selection through <see cref="ISurfaceOperations.IsInSelection"/>.
    /// </remarks>
    public bool IsSelected => _operations.IsInSelection(this);

    internal Node Model { get; }

    /// <summary>
    /// Gets the node's surface node in the surface.
    /// </summary>
    /// <exception cref="InvalidOperationException">The surface has no surface node for the node.</exception>
    internal SurfaceNode SurfaceNode =>
        _surface.TryGetNode(Id, out SurfaceNode surfaceNode)
            ? surfaceNode
            : throw new InvalidOperationException($"The surface has no surface node for node '{Id}'.");

    /// <summary>
    /// Raises <see cref="PropertyChanged"/> for the values read from the node's surface node in the surface.
    /// </summary>
    /// <remarks>
    /// Called by whoever changed the surface node.
    /// </remarks>
    internal void NotifySurfaceNodeChanged()
    {
        OnPropertyChanged(nameof(X));
        OnPropertyChanged(nameof(Y));
        OnPropertyChanged(nameof(Radius));
    }

    /// <summary>
    /// Raises <see cref="PropertyChanged"/> for <see cref="IsSelected"/>.
    /// </summary>
    /// <remarks>
    /// Called by whoever changed the selection.
    /// </remarks>
    internal void NotifySelectionChanged() => OnPropertyChanged(nameof(IsSelected));

    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
