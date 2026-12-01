using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using Fleetwatch.Client.Models;
using Fleetwatch.Client.Views;

namespace Fleetwatch.Client;

public partial class MainWindow : Window
{
    public static MainWindow? Instance { get; private set; }

    private readonly DispatcherTimer _toastTimer = new() { Interval = TimeSpan.FromSeconds(3.2) };

    private static readonly List<NavGroup> Nav =
    [
        new("OVERVIEW", [
            new NavItem { Key = "home", Title = "Home", Glyph = "", Tagline = "Welcome to FleetHawk." },
        ]),
        new("INVENTORY", [
            new NavItem { Key = "devices", Title = "Devices", Glyph = "", IsNew = true,
                          Tagline = "Track every device you look after." },
        ]),
        new("MANAGING", [
            new NavItem { Key = "updates", Title = "Updates", Glyph = "", IsComingSoon = true,
                          Tagline = "Keep computers up to date remotely." },
            new NavItem { Key = "help", Title = "Help requests", Glyph = "", IsComingSoon = true,
                          Tagline = "Family can ask you for help." },
        ]),
    ];

    private readonly Dictionary<string, NavItem> _byKey;

    public MainWindow()
    {
        InitializeComponent();
        Instance = this;

        _byKey = Nav.SelectMany(g => g.Items).ToDictionary(i => i.Key);
        NavGroups.ItemsSource = Nav;

        _toastTimer.Tick += (_, _) => { _toastTimer.Stop(); Toast.Visibility = Visibility.Collapsed; };
        App.ThemeChanged += (_, _) => UpdateThemeButton();
        UpdateThemeButton();

        Loaded += (_, _) => Select("devices");
    }

    // ----- Navigation -----

    private void Nav_Checked(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: NavItem item })
            Show(item);
    }

    public void Select(string key)
    {
        if (_byKey.TryGetValue(key, out var item))
        {
            if (item.IsSelected) Show(item);
            else item.IsSelected = true; // fires Nav_Checked → Show
        }
    }

    private void Show(NavItem item)
    {
        object page = item.Key switch
        {
            "home" => new HomeView(),
            "devices" => new DevicesView(),
            _ => new ComingSoonView(item.Title, item.Tagline),
        };
        SetPage(page);
    }

    private void SetPage(object page)
    {
        PageHost.Content = page;
        PageScroller.ScrollToTop();
        var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
        PageHost.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(170)) { EasingFunction = ease });
        PageShift.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(10, 0, TimeSpan.FromMilliseconds(210)) { EasingFunction = ease });
    }

    public void SetStatus(string text) => StatusText.Text = text;

    // ----- Theme -----

    private void Theme_Click(object sender, RoutedEventArgs e) => App.ToggleTheme();

    private void UpdateThemeButton()
    {
        // Moon when light (switch to dark); sun when dark (switch to light).
        ThemeGlyph.Text = App.IsDark ? "" : "";
        ThemeLabel.Text = App.IsDark ? "Light mode" : "Dark mode";
    }

    // ----- Toast -----

    public void ShowToast(string message)
    {
        ToastText.Text = message;
        Toast.Visibility = Visibility.Visible;
        _toastTimer.Stop();
        _toastTimer.Start();
    }
}
