using System.IO;
using System.Windows;
using System.Windows.Controls;
using PrathamNidhi.Application.UseCases;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;
using PrathamNidhi.Core.Interfaces;
using PrathamNidhi.Infrastructure.Config;
using PrathamNidhi.Infrastructure.Database;
using PrathamNidhi.Infrastructure.Repositories;
using PrathamNidhi.Infrastructure.Security;
using PrathamNidhi.Utils.Security;

namespace PrathamNidhi.Desktop;

public partial class AuthWorkspaceWindow : Window
{
    private readonly IAppTextService _text;
    private readonly string _dbPath;
    private readonly string _recoveryFolder;
    private readonly string _dbKey = Environment.MachineName + "-PrathamNidhi-LocalKey";
    private OwnerLoginUseCase? _loginUseCase;
    private bool _showSetupPin;
    private bool _showLoginPin;

    public AuthWorkspaceWindow(IAppTextService textService)
    {
        _text = textService;
        AppEnvironment env = AppEnvironment.Development;
#if !DEBUG
        env = AppEnvironment.Production;
#endif
        _dbPath = AppEnvironmentPaths.GetDatabasePath(env);
        _recoveryFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "PrathamNidhi");
        InitializeComponent();
        ApplyLabels();
        SwitchInitialPanel();
        Loaded += async (_, _) => await TryAutoResumeAsync();
    }

    private async Task TryAutoResumeAsync()
    {
        string today = DateTime.Now.ToString("yyyy-MM-dd");
        if (!File.Exists(_dbPath) || !SessionPreferenceService.IsUnlockedToday(_recoveryFolder, today)) { return; }
        SessionPreferences prefs = SessionPreferenceService.Load(_recoveryFolder);
        AppUser? user = await new SqlCipherUserRepository(new AppDbContext(_dbPath, _dbKey)).GetByIdAsync(prefs.LastUserId);
        if (user is not null && user.IsActive) { await OpenDashboardDirectAsync(user); }
    }

    private void ApplyLabels()
    {
        Title = _text.Get("brand.name");
        LblOwnerName.Text = _text.Get("setup.owner_label");
        LblSetupPin.Text = _text.Get("setup.pin_label");
        LblConfirmPin.Text = _text.Get("setup.confirm_pin_label");
        BtnCreateAccount.Content = _text.Get("setup.btn_create");
        LblLoginPin.Text = _text.Get("setup.pin_label");
        BtnUnlock.Content = _text.Get("login.btn_unlock");
        LblRecoveryKey.Text = _text.Get("login.recovery_label");
        BtnRecoveryUnlock.Content = _text.Get("login.btn_recovery");
        BtnToggleSetupPin.Content = _text.Get("pin.view");
        BtnToggleLoginPin.Content = _text.Get("pin.view");
    }

    private void SwitchInitialPanel()
    {
        bool exists = File.Exists(_dbPath);
        PanelSetup.Visibility = exists ? Visibility.Collapsed : Visibility.Visible;
        PanelLogin.Visibility = exists ? Visibility.Visible : Visibility.Collapsed;
        TxtHeaderTitle.Text = _text.Get(exists ? "login.title" : "setup.title");
        TxtHeaderSub.Text = _text.Get(exists ? "login.subtitle" : "setup.subtitle");
        if (exists) { _loginUseCase = CreateLoginUseCase(); }
    }

    private void OnToggleSetupPinClick(object sender, RoutedEventArgs e)
    {
        _showSetupPin = !_showSetupPin;
        TogglePinPair(PwdSetupPin, TxtSetupPinVisible, _showSetupPin);
        TogglePinPair(PwdConfirmPin, TxtConfirmPinVisible, _showSetupPin);
        BtnToggleSetupPin.Content = _text.Get(_showSetupPin ? "pin.hide" : "pin.view");
    }

    private void OnToggleLoginPinClick(object sender, RoutedEventArgs e)
    {
        _showLoginPin = !_showLoginPin;
        TogglePinPair(PwdLoginPin, TxtLoginPinVisible, _showLoginPin);
        BtnToggleLoginPin.Content = _text.Get(_showLoginPin ? "pin.hide" : "pin.view");
    }

    private static void TogglePinPair(PasswordBox pwd, TextBox txt, bool show)
    {
        if (show) { txt.Text = pwd.Password; pwd.Visibility = Visibility.Collapsed; txt.Visibility = Visibility.Visible; }
        else { pwd.Password = txt.Text; txt.Visibility = Visibility.Collapsed; pwd.Visibility = Visibility.Visible; }
    }

    private static string ReadPin(PasswordBox pwd, TextBox txt, bool isVisible) =>
        isVisible ? txt.Text : pwd.Password;

    private async void OnCreateAccountClick(object sender, RoutedEventArgs e)
    {
        string name = TxtOwnerName.Text.Trim();
        string pin = ReadPin(PwdSetupPin, TxtSetupPinVisible, _showSetupPin);
        string confirm = ReadPin(PwdConfirmPin, TxtConfirmPinVisible, _showSetupPin);
        if (string.IsNullOrWhiteSpace(name)) { TxtFeedback.Text = _text.Get("setup.invalid_name"); return; }
        if (!OwnerLoginUseCase.IsValidPinFormat(pin)) { TxtFeedback.Text = _text.Get("setup.invalid_pin"); return; }
        if (pin != confirm) { TxtFeedback.Text = _text.Get("setup.pin_mismatch"); return; }

        try
        {
            AppDbContext db = new(_dbPath, _dbKey);
            InitDatabaseUseCase init = new(new SqlCipherDbInitializer(), new SqlCipherUserRepository(db), new RecoveryKeyService());
            InitDatabaseResult res = await init.ExecuteAsync(_dbPath, _dbKey, name, PinHashHelper.HashPin(pin), _recoveryFolder, _text.CurrentLocale);
            TxtFeedback.Text = $"{_text.Get("setup.success")} {res.RecoveryKeyPath}";
            SwitchInitialPanel();
        }
        catch (Exception ex) { TxtFeedback.Text = ex.Message; }
    }

    private async void OnUnlockClick(object sender, RoutedEventArgs e)
    {
        _loginUseCase ??= CreateLoginUseCase();
        string pin = ReadPin(PwdLoginPin, TxtLoginPinVisible, _showLoginPin);
        LoginResult res = await _loginUseCase.LoginAsync(pin, Environment.MachineName);
        if (res.Success && res.User is not null) { await OpenDashboardDirectAsync(res.User); return; }

        if (!_loginUseCase.IsLockedOut)
        {
            AppUser? staffUser = await new SqlCipherAuthRepository(new AppDbContext(_dbPath, _dbKey)).FindActiveUserByPinAsync(pin);
            if (staffUser is not null) { await OpenDashboardDirectAsync(staffUser); return; }
        }
        PanelRecovery.Visibility = _loginUseCase.IsLockedOut ? Visibility.Visible : Visibility.Collapsed;
        TxtFeedback.Text = _text.Get(_loginUseCase.IsLockedOut ? "error.pin_locked" : "error.pin_failed");
    }

    private async void OnRecoveryUnlockClick(object sender, RoutedEventArgs e)
    {
        string keyFile = Path.Combine(_recoveryFolder, "Recovery_Key.txt");
        string expected = File.Exists(keyFile) ? File.ReadLines(keyFile).LastOrDefault() ?? string.Empty : string.Empty;
        if (_loginUseCase is null || !_loginUseCase.TryUnlockWithRecoveryPhrase(TxtRecoveryPhrase.Text, expected))
        {
            TxtFeedback.Text = _text.Get("error.pin_failed");
            return;
        }
        AppUser? owner = await new SqlCipherAuthRepository(new AppDbContext(_dbPath, _dbKey)).GetPrimaryOwnerAsync();
        if (owner is not null) { await OpenDashboardDirectAsync(owner); }
    }

    private async Task OpenDashboardDirectAsync(AppUser user)
    {
        AppDbContext db = new(_dbPath, _dbKey);
        ClockTamperingGuard guard = new(new SqlCipherActivityLogRepository(db));
        if (await guard.CheckClockAsync(DateTime.UtcNow, user.UserId, Environment.MachineName) == AppErrorCode.ClockTampering)
        {
            TxtFeedback.Text = _text.Get("error.clock_tampering");
            return;
        }
        DayLockAndAdjustmentUseCase dayLock = new(new SqlCipherDayLockRepository(db), new SqlCipherBillRepository(db), new SqlCipherActivityLogRepository(db));
        await dayLock.LockPastDaysAsync(DateTime.Now.ToString("yyyy-MM-dd"), user.UserId, Environment.MachineName);

        bool keep = ChkKeepUnlocked.IsChecked == true;
        if (!string.IsNullOrWhiteSpace(user.PreferredLocale)) { _text.SetLocale(user.PreferredLocale); }
        SessionPreferences prev = SessionPreferenceService.Load(_recoveryFolder);
        SessionPreferenceService.Save(_recoveryFolder, prev with
        {
            PreferredLocale = _text.CurrentLocale,
            KeepUnlockedToday = keep,
            UnlockedDateLocal = keep ? DateTime.Now.ToString("yyyy-MM-dd") : string.Empty,
            LastUserId = user.UserId
        });

        try
        {
            Hide();
            Owner?.Hide();
            DailyEntryWindow dashboard = new(_text, db, user, _dbPath, _recoveryFolder);
            dashboard.ShowDialog();
            Owner?.Show();
            Close();
        }
        catch (Exception ex)
        {
            Show();
            TxtFeedback.Text = ex.Message;
        }
    }

    private OwnerLoginUseCase CreateLoginUseCase()
    {
        AppDbContext db = new(_dbPath, _dbKey);
        return new OwnerLoginUseCase(new SqlCipherAuthRepository(db), new SqlCipherActivityLogRepository(db));
    }
}
