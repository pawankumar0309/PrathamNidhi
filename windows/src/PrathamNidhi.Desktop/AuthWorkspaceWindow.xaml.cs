using System.IO;
using System.Windows;
using PrathamNidhi.Application.UseCases;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;
using PrathamNidhi.Core.Interfaces;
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
    private AppUser? _currentUser;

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
    }

    private void ApplyLabels()
    {
        Title = _text.Get("brand.name");
        LblOwnerName.Text = _text.Get("setup.owner_label");
        LblSetupPin.Text = _text.Get("setup.pin_label");
        BtnCreateAccount.Content = _text.Get("setup.btn_create");
        LblLoginPin.Text = _text.Get("setup.pin_label");
        BtnUnlock.Content = _text.Get("login.btn_unlock");
        LblRecoveryKey.Text = _text.Get("login.recovery_label");
        BtnRecoveryUnlock.Content = _text.Get("login.btn_recovery");
        BtnRunDayLock.Content = _text.Get("home.btn_lock_past");
        BtnOpenEntries.Content = _text.Get("home.btn_open_entries");
        BtnExportBackup.Content = _text.Get("home.btn_backup");
    }

    private void SwitchInitialPanel()
    {
        bool exists = File.Exists(_dbPath);
        PanelSetup.Visibility = exists ? Visibility.Collapsed : Visibility.Visible;
        PanelLogin.Visibility = exists ? Visibility.Visible : Visibility.Collapsed;
        TxtHeaderTitle.Text = _text.Get(exists ? "login.title" : "setup.title");
        TxtHeaderSub.Text = _text.Get(exists ? "login.subtitle" : "setup.subtitle");
        if (exists)
        {
            _loginUseCase = CreateLoginUseCase();
        }
    }

    private async void OnCreateAccountClick(object sender, RoutedEventArgs e)
    {
        string name = TxtOwnerName.Text.Trim();
        string pin = PwdSetupPin.Password;
        if (string.IsNullOrWhiteSpace(name)) { TxtFeedback.Text = _text.Get("setup.invalid_name"); return; }
        if (!OwnerLoginUseCase.IsValidPinFormat(pin)) { TxtFeedback.Text = _text.Get("setup.invalid_pin"); return; }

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
        LoginResult res = await _loginUseCase.LoginAsync(PwdLoginPin.Password, Environment.MachineName);
        if (res.Success && res.User is not null)
        {
            await EnterWorkspaceAsync(res.User);
            return;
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
        if (owner is not null) { await EnterWorkspaceAsync(owner); }
    }

    private async Task EnterWorkspaceAsync(AppUser user)
    {
        ClockTamperingGuard guard = new(new SqlCipherActivityLogRepository(new AppDbContext(_dbPath, _dbKey)));
        if (await guard.CheckClockAsync(DateTime.UtcNow, user.UserId, Environment.MachineName) == AppErrorCode.ClockTampering)
        {
            TxtFeedback.Text = _text.Get("error.clock_tampering");
            return;
        }
        _currentUser = user;
        PanelLogin.Visibility = Visibility.Collapsed;
        PanelWorkspace.Visibility = Visibility.Visible;
        TxtWelcomeUser.Text = $"{_text.Get("home.welcome")}, {user.FullName} ({user.Role})";
        TxtDayLockStatus.Text = _text.Get("home.daylock_ok");
        TxtFeedback.Text = string.Empty;
    }

    private async void OnRunDayLockClick(object sender, RoutedEventArgs e)
    {
        if (_currentUser is null) { return; }
        AppDbContext db = new(_dbPath, _dbKey);
        DayLockAndAdjustmentUseCase useCase = new(new SqlCipherDayLockRepository(db), new SqlCipherBillRepository(db), new SqlCipherActivityLogRepository(db));
        int locked = await useCase.LockPastDaysAsync(DateTime.Now.ToString("yyyy-MM-dd"), _currentUser.UserId, Environment.MachineName);
        TxtDayLockStatus.Text = $"{_text.Get("home.daylock_ok")} ({locked})";
    }

    private void OnOpenEntriesClick(object sender, RoutedEventArgs e)
    {
        if (_currentUser is null) { return; }
        DailyEntryWindow window = new(_text, new AppDbContext(_dbPath, _dbKey), _currentUser) { Owner = this };
        window.ShowDialog();
    }

    private async void OnExportBackupClick(object sender, RoutedEventArgs e)
    {
        if (_currentUser is null) { return; }
        AppDbContext db = new(_dbPath, _dbKey);
        BackupAndSyncUseCase backup = new(new EncryptedBackupService(), new SqlCipherSyncQueueRepository(db), new SqlCipherActivityLogRepository(db));
        string saved = await backup.ExportBackupAsync(_dbPath, Path.Combine(_recoveryFolder, "Backups"), _currentUser.UserId, Environment.MachineName);
        TxtFeedback.Foreground = (System.Windows.Media.Brush)FindResource("SuccessDarkBrush");
        TxtFeedback.Text = $"{_text.Get("home.backup_saved")} {saved}";
    }

    private OwnerLoginUseCase CreateLoginUseCase()
    {
        AppDbContext db = new(_dbPath, _dbKey);
        return new OwnerLoginUseCase(new SqlCipherAuthRepository(db), new SqlCipherActivityLogRepository(db));
    }
}
