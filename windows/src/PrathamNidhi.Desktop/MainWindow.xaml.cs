using System.Windows;

namespace PrathamNidhi.Desktop;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnGetStartedClick(object sender, RoutedEventArgs e)
    {
        MessageBox.Show(
            "Phase 6A Foundation Ready!\n\n" +
            "• 100% Offline SQLCipher (.hdbx) Vault & 10 Tables Active\n" +
            "• Zero Data Tracking & Local-Only Storage\n\n" +
            "Phase 6B (Master PIN Setup & Daily Billing Screen) will open here next.",
            "PrathamNidhi — Phase 6A",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }
}
