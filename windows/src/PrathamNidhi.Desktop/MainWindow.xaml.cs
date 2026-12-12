using System.Windows;
using PrathamNidhi.Core.Interfaces;
using PrathamNidhi.Infrastructure.Localization;

namespace PrathamNidhi.Desktop;

public partial class MainWindow : Window
{
    private readonly IAppTextService _textService = new JsonAppTextService();

    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnGetStartedClick(object sender, RoutedEventArgs e)
    {
        MessageBox.Show(
            _textService.Get("phase6a.ready_body"),
            _textService.Get("phase6a.ready_title"),
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }
}
