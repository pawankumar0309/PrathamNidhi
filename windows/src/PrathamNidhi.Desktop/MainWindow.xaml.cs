using System.Windows;
using System.Windows.Controls;
using PrathamNidhi.Core.Interfaces;
using PrathamNidhi.Infrastructure.Localization;

namespace PrathamNidhi.Desktop;

public partial class MainWindow : Window
{
    private readonly IAppTextService _text = new JsonAppTextService("en");

    public MainWindow()
    {
        InitializeComponent();
        ApplyLocalizedText();
    }

    private void OnLanguageChanged(object sender, SelectionChangedEventArgs e)
    {
        if (CmbLanguage?.SelectedItem is ComboBoxItem item && item.Tag is string locale)
        {
            _text.SetLocale(locale);
            ApplyLocalizedText();
        }
    }

    private void ApplyLocalizedText()
    {
        Title = _text.Get("app.title");
        TxtBrandName.Text = _text.Get("brand.name");
        TxtTagline.Text = _text.Get("brand.tagline");
        TxtOfflineBadge.Text = $"● {_text.Get("badge.offline_ready")}";
        TxtTrust1.Text = $"✓ {_text.Get("trust.zero_tracking")}";
        TxtTrust2.Text = $"✓ {_text.Get("trust.offline")}";
        TxtTrust3.Text = $"✓ {_text.Get("trust.safe_storage")}";
        ApplyCardText();
        BtnGetStarted.Content = $"{_text.Get("cta.get_started")} →";
        TxtFooter.Text = _text.Get("footer.text");
    }

    private void ApplyCardText()
    {
        TxtCard1Title.Text = $"🎙️  {_text.Get("card1.title")}";
        TxtCard1Line1.Text = $"•  {_text.Get("card1.line1")}";
        TxtCard1Line2.Text = $"•  {_text.Get("card1.line2")}";
        TxtCard2Title.Text = $"🧾  {_text.Get("card2.title")}";
        TxtCard2Line1.Text = $"•  {_text.Get("card2.line1")}";
        TxtCard2Line2.Text = $"•  {_text.Get("card2.line2")}";
        TxtCard3Title.Text = $"⏰  {_text.Get("card3.title")}";
        TxtCard3Line1.Text = $"•  {_text.Get("card3.line1")}";
        TxtCard3Line2.Text = $"•  {_text.Get("card3.line2")}";
        TxtCard4Title.Text = $"🔄  {_text.Get("card4.title")}";
        TxtCard4Line1.Text = $"•  {_text.Get("card4.line1")}";
        TxtCard4Line2.Text = $"•  {_text.Get("card4.line2")}";
    }

    private void OnGetStartedClick(object sender, RoutedEventArgs e)
    {
        MessageBox.Show(
            _text.Get("phase6a.ready_body"),
            _text.Get("phase6a.ready_title"),
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }
}
