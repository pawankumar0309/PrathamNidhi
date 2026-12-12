using System.Windows;
using Microsoft.Extensions.DependencyInjection;

namespace PrathamNidhi.Desktop;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        ServiceCollection services = new();
        services.AddWpfBlazorWebView();
        Resources.Add("services", services.BuildServiceProvider());
        InitializeComponent();
    }
}
