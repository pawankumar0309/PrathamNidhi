using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Interfaces;
using PrathamNidhi.Infrastructure.Config;
using PrathamNidhi.Infrastructure.Localization;

namespace PrathamNidhi.Desktop;

public partial class MainWindow : Window
{
    private readonly string _prefsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "PrathamNidhi");
    private readonly IAppTextService _text = new JsonAppTextService("en");
    private readonly AccessibilitySettings _a11y = new();

    public MainWindow()
    {
        InitializeComponent();
        SessionPreferences prefs = SessionPreferenceService.Load(_prefsFolder);
        _text.SetLocale(prefs.PreferredLocale);
        PopulateAll24Languages();
        ApplyLocalizedText();
        Loaded += (_, _) =>
        {
            if (SessionPreferenceService.IsUnlockedToday(_prefsFolder, DateTime.Now.ToString("yyyy-MM-dd")))
            {
                new AuthWorkspaceWindow(_text) { Owner = this }.ShowDialog();
            }
        };
    }

    private void PopulateAll24Languages()
    {
        foreach (LocaleOption locale in SupportedLocales.All)
        {
            CmbLanguage.Items.Add(new ComboBoxItem { Content = locale.DisplayName, Tag = locale.Code });
        }
        CmbLanguage.SelectedIndex = Math.Max(0, SupportedLocales.All.ToList().FindIndex(l => l.Code == _text.CurrentLocale));
    }

    private void OnLanguageChanged(object sender, SelectionChangedEventArgs e)
    {
        if (CmbLanguage?.SelectedItem is ComboBoxItem item && item.Tag is string locale)
        {
            _text.SetLocale(locale);
            SessionPreferences prev = SessionPreferenceService.Load(_prefsFolder);
            SessionPreferenceService.Save(_prefsFolder, prev with { PreferredLocale = locale });
            FlowDirection = SupportedLocales.IsRightToLeft(locale) ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            ApplyLocalizedText();
        }
    }

    private void OnToggleA11yBar(object sender, RoutedEventArgs e) =>
        A11yBar.Visibility = A11yBar.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;

    private void OnFontIncClick(object sender, RoutedEventArgs e) => ScaleFonts(0.1);
    private void OnFontDecClick(object sender, RoutedEventArgs e) => ScaleFonts(-0.1);

    private void ScaleFonts(double delta)
    {
        _a11y.FontScale = Math.Clamp(_a11y.FontScale + delta, 0.85, 1.35);
        MainContentStack.LayoutTransform = new ScaleTransform(_a11y.FontScale, _a11y.FontScale);
    }

    private void OnHighContrastChanged(object sender, RoutedEventArgs e)
    {
        _a11y.HighContrast = ChkHighContrast.IsChecked == true;
        Background = (Brush)FindResource(_a11y.HighContrast ? "TextPrimaryBrush" : "AppBgBrush");
    }

    private void ApplyLocalizedText()
    {
        Title = _text.Get("app.title");
        TxtBrandName.Text = _text.Get("brand.name");
        TxtTagline.Text = _text.Get("brand.tagline");
        TxtOfflineBadge.Text = $"● {_text.Get("badge.offline_ready")}";
        BtnA11yToggle.Content = _text.Get("a11y.toggle");
        BtnFontDec.Content = _text.Get("a11y.font_dec");
        BtnFontInc.Content = _text.Get("a11y.font_inc");
        ChkHighContrast.Content = _text.Get("a11y.contrast");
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
        AuthWorkspaceWindow workspace = new(_text) { Owner = this };
        workspace.ShowDialog();
    }
}
