using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Markup.Xaml.Styling;
using System;
using System.Linq;

namespace AppCfa;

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
            desktop.MainWindow = new MainWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }

    public void SetTheme(bool isDarkMode)
    {
        var colors = isDarkMode
            ? new StyleInclude(new System.Uri("avares://AppCfa/")) { Source = new Uri("avares://AppCfa/Styles/Colors.Dark.axaml")}
            : new StyleInclude(new System.Uri("avares://AppCfa/")) { Source = new Uri("avares://AppCfa/Styles/Colors.Light.axaml")};

        var existing = this.Styles.FirstOrDefault(s => s is StyleInclude si && (si.Source?.OriginalString.Contains("Colors.") ?? false));
        if (existing != null)
        {
            this.Styles.Remove(existing);
        }
        this.Styles.Insert(1, colors);
    }
}