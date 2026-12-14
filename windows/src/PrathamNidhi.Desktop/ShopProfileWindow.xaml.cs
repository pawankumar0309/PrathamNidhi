using System.Windows;
using PrathamNidhi.Core.Interfaces;
using PrathamNidhi.Infrastructure.Config;

namespace PrathamNidhi.Desktop;

public partial class ShopProfileWindow : Window
{
    private readonly IAppTextService _text;
    private readonly string _folder;

    public ShopProfileWindow(IAppTextService text, string folder)
    {
        _text = text;
        _folder = folder;
        InitializeComponent();
        ApplyLabels();
        ShopProfile existing = ShopProfileService.Load(_folder);
        TxtShopName.Text = existing.ShopName;
        TxtPhone.Text = existing.Phone;
        TxtAddress.Text = existing.Address;
    }

    private void ApplyLabels()
    {
        Title = _text.Get("shop.title");
        TxtTitle.Text = _text.Get("shop.title");
        LblShopName.Text = _text.Get("shop.name_label");
        LblPhone.Text = _text.Get("shop.phone_label");
        LblAddress.Text = _text.Get("shop.address_label");
        BtnSave.Content = _text.Get("shop.btn_save");
    }

    private void OnSaveClick(object sender, RoutedEventArgs e)
    {
        string name = TxtShopName.Text.Trim();
        if (string.IsNullOrWhiteSpace(name)) { return; }
        ShopProfileService.Save(_folder, new ShopProfile(name, TxtPhone.Text.Trim(), TxtAddress.Text.Trim()));
        TxtStatus.Text = _text.Get("shop.saved_ok");
    }
}

