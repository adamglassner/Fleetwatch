using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using Fleetwatch.Client.Models;

namespace Fleetwatch.Client.Services;

/// <summary>Loads and saves the device list as JSON under %APPDATA%\BytehawkStudio\FleetHawk.</summary>
public static class DeviceStore
{
    public static string Root { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "BytehawkStudio", "FleetHawk");

    private static string FilePath => Path.Combine(Root, "devices.json");

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
    };

    public static List<Device> Load()
    {
        try
        {
            if (!File.Exists(FilePath)) return [];
            var json = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<List<Device>>(json, Options) ?? [];
        }
        catch
        {
            return [];
        }
    }

    public static void Save(IEnumerable<Device> devices)
    {
        try
        {
            Directory.CreateDirectory(Root);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(devices, Options));
        }
        catch
        {
            // Best-effort; a failed save shouldn't crash the app.
        }
    }
}
