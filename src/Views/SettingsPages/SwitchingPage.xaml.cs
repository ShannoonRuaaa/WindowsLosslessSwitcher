using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;

namespace WindowsLosslessSwitcher.Views.SettingsPages;

public partial class SwitchingPage : UserControl
{
    public SwitchingPage()
    {
        InitializeComponent();
    }

    private void OpenAppleMusicQuality(object sender, System.Windows.RoutedEventArgs e)
        => new AppleMusicQualityWindow { Owner = System.Windows.Window.GetWindow(this) }.Show();

    private void OpenDownloadPlans(object sender, System.Windows.RoutedEventArgs e)
        => new DownloadPlansWindow { Owner = System.Windows.Window.GetWindow(this) }.Show();
}
