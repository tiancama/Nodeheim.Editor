using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Nodeheim.Editor.Domain;
using Nodeheim.Issues;
using Nodeheim.Persistence;

namespace Nodeheim.Editor.Presentation;

/// <summary>
/// Represents the editor application with its currently active document.
/// </summary>
public class ShellViewModel : INotifyPropertyChanged
{
    private readonly IDocumentRepository _documentRepository;
    private readonly SectionKey<Surface> _surfaceSectionKey;

    /// <summary>
    /// Initializes a new instance of the <see cref="ShellViewModel"/> class with an empty document.
    /// </summary>
    /// <param name="documentRepository">The repository through which documents are loaded.</param>
    /// <param name="surfaceSectionKey">The section key through which the surface is reached in a document.</param>

    public ShellViewModel(IDocumentRepository documentRepository, SectionKey<Surface> surfaceSectionKey)
    {
        _documentRepository = documentRepository;
        _surfaceSectionKey = surfaceSectionKey;
        New();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Gets the document that is currently open in the editor.
    /// </summary>
    public DocumentViewModel ActiveDocument { get; private set => SetProperty(ref field, value); }

    public IReadOnlyList<IDocumentFormat> Formats => _documentRepository.Formats;

    [MemberNotNull(nameof(ActiveDocument))]
    public void Open(NodeheimDocument document) => ActiveDocument = new(document, _surfaceSectionKey);

    /// <summary>
    /// Replaces the active document with a new, empty document.
    /// </summary>
    [MemberNotNull(nameof(ActiveDocument))]
    public void New() => Open(_documentRepository.Create());

    /// <summary>
    /// Loads the document at the specified location and opens it as the active document.
    /// </summary>
    /// <param name="location">The storage location of the document, such as a file path.</param>
    /// <returns>
    /// A report of the issues found while loading, one line per issue, or <see langword="null"/> if there are none.
    /// </returns>
    /// <remarks>
    /// If the document is rejected, the active document remains unchanged. A report alone does not indicate a
    /// failure, because it can consist of discrepancies only. Exceptions from the document repository are not
    /// caught.
    /// </remarks>
    public string? Load(string location)
    {
        IssueCollection issues = new();
        NodeheimDocument? document = _documentRepository.Load(location, issues);

        if (document is not null)
        {
            Open(document);
        }

        return issues.Count == 0 ? null : FormatIssues(issues);
    }

    /// <summary>
    /// Saves the active document to the specified location.
    /// </summary>
    /// <param name="location">The storage location of the document, such as a file path.</param>
    /// <remarks>
    /// The document format is chosen by the file extension of <paramref name="location"/>, ignoring case.
    /// Exceptions from the document repository are not caught.
    /// </remarks>
    /// <exception cref="InvalidOperationException">
    /// No format in <see cref="Formats"/> has the file extension of <paramref name="location"/>.
    /// </exception>
    public void Save(string location)
    {
        string extension = Path.GetExtension(location);
        IDocumentFormat format = _documentRepository.Formats.FirstOrDefault(f =>
                f.DefaultFileExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException($"No document format for '{extension}'.");

        _documentRepository.Save(location, ActiveDocument.Document, format);
    }

    private static string FormatIssues(IReadOnlyCollection<Issue> issues)
    {
        IEnumerable<string> lines = issues.Select(issue => issue.Path is null
            ? $"[{issue.Kind}] {issue.Code}: {issue.Message}"
            : $"[{issue.Kind}] {issue.Code}: {issue.Message} ({issue.Path})");

        return string.Join(Environment.NewLine, lines);
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    private void SetProperty<T>(ref T storage, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(storage, value))
        {
            return;
        }
        storage = value;
        OnPropertyChanged(name);
    }
}
