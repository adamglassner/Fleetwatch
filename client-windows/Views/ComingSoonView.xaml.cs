using System.Windows.Controls;

namespace Fleetwatch.Client.Views;

public partial class ComingSoonView : UserControl
{
    public ComingSoonView(string title, string tagline)
    {
        InitializeComponent();
        TitleText.Text = title;
        TaglineText.Text = tagline;
    }
}
