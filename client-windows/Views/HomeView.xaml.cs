using System.Windows.Controls;

namespace Fleetwatch.Client.Views;

public partial class HomeView : UserControl
{
    public HomeView() => InitializeComponent();

    private void GoDevices_Click(object sender, System.Windows.RoutedEventArgs e)
        => MainWindow.Instance?.Select("devices");
}
