using System.Windows;
using System.Windows.Controls;
using PrathamNidhi.Application.UseCases;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;
using PrathamNidhi.Core.Interfaces;
using PrathamNidhi.Infrastructure.Database;
using PrathamNidhi.Infrastructure.Localization;
using PrathamNidhi.Infrastructure.Repositories;
using PrathamNidhi.Utils.Security;

namespace PrathamNidhi.Desktop;

public sealed record StaffRowItem(string UserId, string DisplayText, string DisableLabel);

public partial class StaffManagementWindow : Window
{
    private readonly IAppTextService _text;
    private readonly AppDbContext _db;
    private bool _showPin;

    public StaffManagementWindow(IAppTextService text, AppDbContext db)
    {
        _text = text;
        _db = db;
        InitializeComponent();
        foreach (LocaleOption l in SupportedLocales.All) { CmbStaffLocale.Items.Add(new ComboBoxItem { Content = l.DisplayName, Tag = l.Code }); }
        CmbStaffLocale.SelectedIndex = 0;
        ApplyLabels();
        Loaded += async (_, _) => await RefreshStaffAsync();
    }

    private void ApplyLabels()
    {
        Title = _text.Get("staff.title");
        TxtTitle.Text = _text.Get("staff.title");
        LblStaffName.Text = _text.Get("staff.name_label");
        LblStaffPin.Text = _text.Get("staff.pin_label");
        LblConfirmPin.Text = _text.Get("setup.confirm_pin_label");
        BtnAddStaff.Content = _text.Get("staff.btn_add");
        BtnTogglePin.Content = _text.Get("pin.view");
    }

    private void OnTogglePinClick(object sender, RoutedEventArgs e)
    {
        _showPin = !_showPin;
        TogglePair(PwdStaffPin, TxtStaffPinVisible, _showPin);
        TogglePair(PwdConfirmPin, TxtConfirmPinVisible, _showPin);
        BtnTogglePin.Content = _text.Get(_showPin ? "pin.hide" : "pin.view");
    }

    private static void TogglePair(PasswordBox pwd, TextBox txt, bool show)
    {
        if (show) { txt.Text = pwd.Password; pwd.Visibility = Visibility.Collapsed; txt.Visibility = Visibility.Visible; }
        else { pwd.Password = txt.Text; txt.Visibility = Visibility.Collapsed; pwd.Visibility = Visibility.Visible; }
    }

    private async void OnAddStaffClick(object sender, RoutedEventArgs e)
    {
        string name = TxtStaffName.Text.Trim();
        string pin = _showPin ? TxtStaffPinVisible.Text : PwdStaffPin.Password;
        string confirm = _showPin ? TxtConfirmPinVisible.Text : PwdConfirmPin.Password;

        if (string.IsNullOrWhiteSpace(name)) { TxtStatus.Text = _text.Get("setup.invalid_name"); return; }
        if (!OwnerLoginUseCase.IsValidPinFormat(pin)) { TxtStatus.Text = _text.Get("setup.invalid_pin"); return; }
        if (pin != confirm) { TxtStatus.Text = _text.Get("setup.pin_mismatch"); return; }

        string locale = (CmbStaffLocale.SelectedItem as ComboBoxItem)?.Tag as string ?? _text.CurrentLocale;
        AppUser staff = new() { FullName = name, Role = UserRole.Staff, PinHash = PinHashHelper.HashPin(pin), PreferredLocale = locale };
        await new SqlCipherUserRepository(_db).CreateUserAsync(staff);
        TxtStaffName.Clear();
        PwdStaffPin.Clear();
        PwdConfirmPin.Clear();
        TxtStaffPinVisible.Clear();
        TxtConfirmPinVisible.Clear();
        TxtStatus.Text = _text.Get("staff.created_ok");
        await RefreshStaffAsync();
    }

    private async void OnDisableStaffClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string userId)
        {
            await new SqlCipherUserRepository(_db).DeactivateUserAsync(userId);
            await RefreshStaffAsync();
        }
    }

    private async Task RefreshStaffAsync()
    {
        IReadOnlyList<AppUser> staffList = await new SqlCipherUserRepository(_db).GetActiveStaffAsync();
        string disableLbl = _text.Get("staff.btn_disable");
        LstStaff.ItemsSource = staffList.Select(s => new StaffRowItem(s.UserId, $"{s.FullName} (STAFF)", disableLbl)).ToList();
    }
}
