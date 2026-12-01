using System.Globalization;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Fleetwatch.Client.Models;

namespace Fleetwatch.Client.Views;

public partial class DeviceDialog : Window
{
    private readonly Device? _existing;

    /// <summary>The saved device when the dialog closes with OK; null otherwise.</summary>
    public Device? Result { get; private set; }

    public DeviceDialog(Device? existing)
    {
        InitializeComponent();
        _existing = existing;

        foreach (var (_, label, _) in Categories.All)
            CategoryCombo.Items.Add(label);

        if (existing is null)
        {
            TitleText.Text = "Add device";
            CategoryCombo.SelectedIndex = 0;
        }
        else
        {
            TitleText.Text = "Edit device";
            CategoryCombo.SelectedIndex = IndexOf(existing.Category);
            NameBox.Text = existing.Name;
            MakeBox.Text = existing.Make;
            ModelBox.Text = existing.Model;
            SerialBox.Text = existing.SerialNumber;
            SpecsBox.Text = existing.Specs;
            OwnerBox.Text = existing.Owner;
            LocationBox.Text = existing.Location;
            NotesBox.Text = existing.Notes;
            if (DateTime.TryParse(existing.PurchaseDate, CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var dt))
                PurchasePicker.SelectedDate = dt;
        }

        Loaded += (_, _) => NameBox.Focus();
    }

    private static int IndexOf(DeviceCategory cat)
    {
        for (int i = 0; i < Categories.All.Count; i++)
            if (Categories.All[i].Cat == cat) return i;
        return 0;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameBox.Text))
        {
            ErrorText.Text = "Give the device a name.";
            ErrorText.Visibility = Visibility.Visible;
            NameBox.Focus();
            return;
        }

        var d = _existing?.Clone() ?? new Device();
        d.Category = Categories.All[Math.Max(0, CategoryCombo.SelectedIndex)].Cat;
        d.Name = NameBox.Text.Trim();
        d.Make = MakeBox.Text.Trim();
        d.Model = ModelBox.Text.Trim();
        d.SerialNumber = SerialBox.Text.Trim();
        d.Specs = SpecsBox.Text.Trim();
        d.Owner = OwnerBox.Text.Trim();
        d.Location = LocationBox.Text.Trim();
        d.Notes = NotesBox.Text.Trim();
        d.PurchaseDate = PurchasePicker.SelectedDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        Result = d;
        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;

    private void Header_Drag(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton != MouseButton.Left) return;
        // Don't start a drag when the close button was clicked.
        DependencyObject? el = e.OriginalSource as DependencyObject;
        while (el is not null)
        {
            if (el is System.Windows.Controls.Button) return;
            el = VisualTreeHelper.GetParent(el);
        }
        try { DragMove(); } catch { }
    }
}
