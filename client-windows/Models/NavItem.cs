using System.ComponentModel;

namespace Fleetwatch.Client.Models;

/// <summary>One sidebar entry. Bound by the NavRadio style (Title, Glyph, Tagline, SOON/NEW badges).</summary>
public sealed class NavItem : INotifyPropertyChanged
{
    public required string Key { get; init; }
    public required string Title { get; init; }
    public required string Glyph { get; init; }
    public string Tagline { get; init; } = "";
    public bool IsNew { get; init; }
    public bool IsComingSoon { get; init; }

    private bool _isSelected;
    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected == value) return;
            _isSelected = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsSelected)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}

public sealed record NavGroup(string Title, List<NavItem> Items);
