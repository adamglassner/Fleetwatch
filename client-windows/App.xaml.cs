using System.IO;
using System.Windows;
using Fleetwatch.Client.Services;

namespace Fleetwatch.Client;

public partial class App : Application
{
    public static bool IsDark { get; private set; }
    public static event EventHandler? ThemeChanged;

    private static string ThemeFile => Path.Combine(DeviceStore.Root, "theme.txt");

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        bool dark = false;
        try { dark = File.Exists(ThemeFile) && File.ReadAllText(ThemeFile).Trim() == "dark"; }
        catch { }
        if (dark) ApplyTheme(true);
    }

    /// <summary>Swaps the palette dictionary (index 0) and notifies views using DynamicResource.</summary>
    public static void ApplyTheme(bool dark)
    {
        IsDark = dark;
        var palette = new ResourceDictionary
        {
            Source = new Uri(dark
                ? "pack://application:,,,/Themes/Dark.xaml"
                : "pack://application:,,,/Themes/Light.xaml", UriKind.Absolute),
        };
        Current.Resources.MergedDictionaries[0] = palette;
        try
        {
            Directory.CreateDirectory(DeviceStore.Root);
            File.WriteAllText(ThemeFile, dark ? "dark" : "light");
        }
        catch { }
        ThemeChanged?.Invoke(null, EventArgs.Empty);
    }

    public static void ToggleTheme() => ApplyTheme(!IsDark);
}
