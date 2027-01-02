using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Nodeheim.Editor.Persistence;
using Nodeheim.Editor.Presentation;
using Nodeheim.Persistence;

namespace Nodeheim.Editor.Desktop;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            IDocumentRepository documentRepository = new DocumentRepositoryBuilder()
                .AddFormat(new JsonFormat())
                .AddFormat(new XmlFormat())
                .UseStorage(new FileStorage())
                .AddOwner(new EngineOwner())
                .AddOwner(new EditorOwner())
                .Build();
            ShellViewModel shell = new(documentRepository, EditorOwner.Surface);
            desktop.MainWindow = new MainWindow() { DataContext = shell };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
