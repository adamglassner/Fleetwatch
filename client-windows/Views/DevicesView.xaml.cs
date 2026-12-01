using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;
using Fleetwatch.Client.Models;
using Fleetwatch.Client.Services;

namespace Fleetwatch.Client.Views;

/// <summary>A row shown in the devices table (display-friendly wrapper around a Device).</summary>
public sealed class DeviceRow
{
    public required Device Device { get; init; }
    public string Name => string.IsNullOrWhiteSpace(Device.Name) ? "(unnamed device)" : Device.Name;
    public string CategoryLabel => Categories.Label(Device.Category);
    public Brush CategoryBrush { get; init; } = Brushes.Gray;
    public string MakeModel => JoinParts(Device.Make, Device.Model, " ");
    public string Serial => string.IsNullOrWhiteSpace(Device.SerialNumber) ? "—" : Device.SerialNumber;
    public string OwnerLocation => JoinParts(Device.Owner, Device.Location, " · ");

    private static string JoinParts(string a, string b, string sep)
    {
        a = a.Trim(); b = b.Trim();
        if (a.Length == 0 && b.Length == 0) return "—";
        if (a.Length == 0) return b;
        if (b.Length == 0) return a;
        return a + sep + b;
    }
}

public partial class DevicesView : UserControl
{
    private List<Device> _devices;
    private DeviceCategory? _filter;   // null = All
    private string _search = "";

    public DevicesView()
    {
        InitializeComponent();
        _devices = DeviceStore.Load();
        BuildChips();
        Refresh();
    }

    private void BuildChips()
    {
        FilterChips.Children.Clear();
        FilterChips.Children.Add(MakeChip("All", null, true));
        foreach (var (cat, label, _) in Categories.All)
            FilterChips.Children.Add(MakeChip(label, cat, false));
    }

    private RadioButton MakeChip(string label, DeviceCategory? cat, bool isChecked)
    {
        var chip = new RadioButton
        {
            Style = (Style)FindResource("ChipRadio"),
            Content = label,
            Tag = cat,
            GroupName = "DevFilter",
            IsChecked = isChecked,
        };
        chip.Checked += (_, _) => { _filter = (DeviceCategory?)chip.Tag; Refresh(); };
        return chip;
    }

    private static Brush BadgeBrush(DeviceCategory cat)
    {
        var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(Categories.Color(cat)));
        brush.Freeze();
        return brush;
    }

    private void Refresh()
    {
        // KPIs (always over the full list).
        int Count(params DeviceCategory[] cats) => _devices.Count(d => cats.Contains(d.Category));
        KpiTotal.Text = _devices.Count.ToString();
        KpiComputers.Text = Count(DeviceCategory.Desktop, DeviceCategory.Laptop).ToString();
        KpiMobile.Text = Count(DeviceCategory.Phone, DeviceCategory.Tablet).ToString();
        KpiOther.Text = (_devices.Count - Count(DeviceCategory.Desktop, DeviceCategory.Laptop,
                                                 DeviceCategory.Phone, DeviceCategory.Tablet)).ToString();

        // Filter + search.
        var q = _search.Trim();
        var rows = _devices
            .Where(d => _filter is null || d.Category == _filter)
            .Where(d => q.Length == 0 || Matches(d, q))
            .OrderBy(d => d.Name, StringComparer.OrdinalIgnoreCase)
            .Select(d => new DeviceRow { Device = d, CategoryBrush = BadgeBrush(d.Category) })
            .ToList();

        RowsHost.ItemsSource = rows;

        bool empty = rows.Count == 0;
        EmptyState.Visibility = empty ? Visibility.Visible : Visibility.Collapsed;
        if (empty)
        {
            bool noneAtAll = _devices.Count == 0;
            EmptyTitle.Text = noneAtAll ? "No devices yet" : "Nothing matches";
            EmptyText.Text = noneAtAll
                ? "Add your first device to start building your inventory."
                : "Try a different category or clear your search.";
        }

        MainWindow.Instance?.SetStatus($"{_devices.Count} device{(_devices.Count == 1 ? "" : "s")} tracked");
    }

    private static bool Matches(Device d, string q)
    {
        bool C(string s) => s.Contains(q, StringComparison.OrdinalIgnoreCase);
        return C(d.Name) || C(d.Make) || C(d.Model) || C(d.SerialNumber)
            || C(d.Owner) || C(d.Location) || C(d.Specs) || C(Categories.Label(d.Category));
    }

    private void Search_Changed(object sender, TextChangedEventArgs e)
    {
        _search = SearchBox.Text;
        SearchHint.Visibility = string.IsNullOrEmpty(_search) ? Visibility.Visible : Visibility.Collapsed;
        Refresh();
    }

    private void Save() => DeviceStore.Save(_devices);

    // ----- Add / edit / delete -----

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new DeviceDialog(null) { Owner = Window.GetWindow(this) };
        if (dlg.ShowDialog() == true && dlg.Result is not null)
        {
            _devices.Add(dlg.Result);
            Save();
            Refresh();
            MainWindow.Instance?.ShowToast($"Added “{dlg.Result.Name}”");
        }
    }

    private void Edit_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { Tag: Device device }) return;
        var dlg = new DeviceDialog(device) { Owner = Window.GetWindow(this) };
        if (dlg.ShowDialog() == true && dlg.Result is not null)
        {
            var i = _devices.FindIndex(d => d.Id == device.Id);
            if (i >= 0) _devices[i] = dlg.Result;
            Save();
            Refresh();
            MainWindow.Instance?.ShowToast("Saved changes");
        }
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { Tag: Device device }) return;
        var name = string.IsNullOrWhiteSpace(device.Name) ? "this device" : $"“{device.Name}”";
        var ok = MessageBox.Show(Window.GetWindow(this),
            $"Remove {name} from your inventory? This can't be undone.",
            "Remove device", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
        if (ok != MessageBoxResult.OK) return;
        _devices.RemoveAll(d => d.Id == device.Id);
        Save();
        Refresh();
        MainWindow.Instance?.ShowToast("Device removed");
    }

    // ----- CSV export -----

    private void Export_Click(object sender, RoutedEventArgs e)
    {
        if (_devices.Count == 0)
        {
            MainWindow.Instance?.ShowToast("Nothing to export yet");
            return;
        }
        var dlg = new SaveFileDialog
        {
            FileName = "fleethawk-devices.csv",
            Filter = "CSV file (*.csv)|*.csv",
            Title = "Export devices",
        };
        if (dlg.ShowDialog() != true) return;

        var sb = new StringBuilder();
        sb.AppendLine("Name,Category,Make,Model,Serial,Specs,Owner,Location,Purchase date,Notes");
        foreach (var d in _devices)
            sb.AppendLine(string.Join(",", new[]
            {
                d.Name, Categories.Label(d.Category), d.Make, d.Model, d.SerialNumber,
                d.Specs, d.Owner, d.Location, d.PurchaseDate ?? "", d.Notes,
            }.Select(Csv)));

        try
        {
            File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);
            MainWindow.Instance?.ShowToast($"Exported {_devices.Count} devices");
        }
        catch (Exception ex)
        {
            MessageBox.Show(Window.GetWindow(this), "Couldn't save the file:\n" + ex.Message,
                "Export failed", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private static string Csv(string value)
    {
        value = (value ?? "").Replace("\r\n", " ").Replace('\n', ' ').Replace('\r', ' ');
        if (value.Contains('"')) value = value.Replace("\"", "\"\"");
        return value.Contains(',') || value.Contains('"') ? $"\"{value}\"" : value;
    }
}
