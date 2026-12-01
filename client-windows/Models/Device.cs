namespace Fleetwatch.Client.Models;

/// <summary>The kinds of device FleetHawk can track.</summary>
public enum DeviceCategory
{
    Desktop,
    Laptop,
    Printer,
    Tv,
    GameConsole,
    Phone,
    Tablet,
    Networking,
    Accessory,
    Other,
}

/// <summary>One tracked piece of hardware.</summary>
public sealed class Device
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public DeviceCategory Category { get; set; } = DeviceCategory.Desktop;
    public string Name { get; set; } = "";
    public string Make { get; set; } = "";
    public string Model { get; set; } = "";
    public string SerialNumber { get; set; } = "";
    public string Specs { get; set; } = "";
    public string Owner { get; set; } = "";
    public string Location { get; set; } = "";
    /// <summary>ISO yyyy-MM-dd, or null.</summary>
    public string? PurchaseDate { get; set; }
    public string Notes { get; set; } = "";

    public Device Clone() => (Device)MemberwiseClone();
}

/// <summary>Display metadata for each category: label and a badge color (works on light and dark).</summary>
public static class Categories
{
    public static readonly IReadOnlyList<(DeviceCategory Cat, string Label, string Color)> All =
    [
        (DeviceCategory.Desktop,     "Desktop",               "#2B6CB0"),
        (DeviceCategory.Laptop,      "Laptop",                "#0E8F86"),
        (DeviceCategory.Printer,     "Printer",               "#8A4FBE"),
        (DeviceCategory.Tv,          "TV",                    "#C2410C"),
        (DeviceCategory.GameConsole, "Game console",          "#C026A3"),
        (DeviceCategory.Phone,       "Phone",                 "#2B8A4E"),
        (DeviceCategory.Tablet,      "Tablet",                "#0891B2"),
        (DeviceCategory.Networking,  "Networking gear",       "#CA8A04"),
        (DeviceCategory.Accessory,   "Peripheral / accessory","#64748B"),
        (DeviceCategory.Other,       "Other",                 "#78716C"),
    ];

    public static string Label(DeviceCategory c) => All.First(x => x.Cat == c).Label;
    public static string Color(DeviceCategory c) => All.First(x => x.Cat == c).Color;
}
