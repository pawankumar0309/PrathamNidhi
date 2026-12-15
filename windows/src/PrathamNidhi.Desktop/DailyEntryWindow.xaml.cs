using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using PrathamNidhi.Application.UseCases;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;
using PrathamNidhi.Core.Interfaces;
using PrathamNidhi.Infrastructure.Config;
using PrathamNidhi.Infrastructure.Database;
using PrathamNidhi.Infrastructure.Localization;
using PrathamNidhi.Infrastructure.Printing;
using PrathamNidhi.Infrastructure.Repositories;
using PrathamNidhi.Infrastructure.Security;
using PrathamNidhi.Infrastructure.Speech;

using PrathamNidhi.Utils.Text;

namespace PrathamNidhi.Desktop;

public sealed record BillCardItem(string BillId, string TitleLine, string SubLine, string PrintLabel, string DeleteLabel, Brush AccentBrush, Visibility ModifiedVisibility, Visibility ReturnVisibility);

public partial class DailyEntryWindow : Window
{
    private const int PageSize = 10;
    private readonly IAppTextService _text;
    private readonly AppDbContext _db;
    private readonly AppUser _user;
    private readonly string _dbPath;
    private readonly string _backupFolder;
    private IReadOnlyList<Bill> _todayBills = [];
    private string _activeFilter = "ALL";
    private int _currentPage = 1;
    private string? _editingBillId;
    private DateTime _selectedDate = DateTime.Now.Date;

    public DailyEntryWindow(IAppTextService text, AppDbContext db, AppUser user, string dbPath = "", string backupFolder = "")
    {
        _text = text;
        _db = db;
        _user = user;
        _dbPath = dbPath;
        _backupFolder = backupFolder;
        InitializeComponent();
        PopulateAll24Languages();
        ApplyLabels();
        Loaded += async (_, _) => await RefreshDashboardAsync();
    }

    private void ApplyLabels()
    {
        Title = _text.Get("entry.window_title");
        TxtOwnerBadge.Text = $"{_user.FullName} ({_user.Role})";
        TxtActiveDate.Text = _selectedDate.ToString("dd MMM yyyy");
        bool isOwner = _user.Role == UserRole.Owner;
        BtnKhata.Content = _text.Get("khata.btn");
        BtnOpening.Content = _text.Get("opening.btn");
        BtnOpening.Visibility = isOwner ? Visibility.Visible : Visibility.Collapsed;
        BtnShop.Content = _text.Get("shop.btn");
        BtnShop.Visibility = isOwner ? Visibility.Visible : Visibility.Collapsed;
        BtnStaff.Content = _text.Get("staff.btn");
        BtnStaff.Visibility = isOwner ? Visibility.Visible : Visibility.Collapsed;
        CardProfit.Visibility = isOwner ? Visibility.Visible : Visibility.Collapsed;
        BtnReports.Content = _text.Get("entry.btn_reports");
        BtnRecoveryKey.Content = _text.Get("home.btn_recovery_view");
        BtnRecoveryKey.Visibility = isOwner ? Visibility.Visible : Visibility.Collapsed;
        BtnBackup.Content = _text.Get("home.btn_backup");
        BtnLock.Content = _text.Get("entry.btn_lock");
        LblSumCash.Text = _text.Get("summary.cash");
        LblSumSales.Text = _text.Get("summary.sales");
        LblSumProfit.Text = _text.Get("summary.profit");
        LblSumCredit.Text = _text.Get("summary.receivables");
        LblQuick.Text = _text.Get("entry.voice_hint");
        TxtBtnSpeak.Text = _text.Get("entry.btn_speak");
        TxtBtnParse.Text = _text.Get("entry.btn_parse");
        LblParty.Text = _text.Get("entry.party_label");
        LblItem.Text = _text.Get("entry.item_label");
        LblAmount.Text = _text.Get("entry.amount_label");
        BtnSaveEntry.Content = _text.Get("entry.btn_save");
        BtnFilterAll.Content = _text.Get("filter.all");
        BtnFilterCash.Content = _text.Get("entry.mode_cash");
        BtnFilterUpi.Content = _text.Get("entry.mode_upi");
        BtnFilterUdhaar.Content = _text.Get("entry.mode_udhaar");
        BtnFilterExpense.Content = _text.Get("entry.type_expense");
        ChipCash.Content = _text.Get("entry.mode_cash");
        ChipUpi.Content = _text.Get("entry.mode_upi");
        ChipUdhaar.Content = _text.Get("entry.mode_udhaar");
        ChipExpense.Content = _text.Get("entry.type_expense");
        TxtSearchBills.ToolTip = _text.Get("entry.search_hint");
        PopulateDropdowns();
    }

    private void PopulateDropdowns()
    {
        CmbEntryType.Items.Clear();
        CmbEntryType.Items.Add(new ComboBoxItem { Content = _text.Get("entry.type_sale"), Tag = BillType.Sale });
        CmbEntryType.Items.Add(new ComboBoxItem { Content = _text.Get("entry.type_purchase"), Tag = BillType.Purchase });
        CmbEntryType.Items.Add(new ComboBoxItem { Content = _text.Get("entry.type_expense"), Tag = BillType.Expense });
        CmbEntryType.SelectedIndex = 0;

        CmbPaymentMode.Items.Clear();
        CmbPaymentMode.Items.Add(new ComboBoxItem { Content = _text.Get("entry.mode_cash"), Tag = PaymentMode.Cash });
        CmbPaymentMode.Items.Add(new ComboBoxItem { Content = _text.Get("entry.mode_udhaar"), Tag = PaymentMode.Udhaar });
        CmbPaymentMode.Items.Add(new ComboBoxItem { Content = "UPI / Online", Tag = PaymentMode.Upi });
        CmbPaymentMode.SelectedIndex = 0;
    }

    private void PopulateAll24Languages()
    {
        foreach (LocaleOption locale in SupportedLocales.All)
        {
            CmbLanguage.Items.Add(new ComboBoxItem { Content = locale.DisplayName, Tag = locale.Code });
        }
        CmbLanguage.SelectedIndex = Math.Max(0, SupportedLocales.All.ToList().FindIndex(l => l.Code == _text.CurrentLocale));
        FlowDirection = SupportedLocales.IsRightToLeft(_text.CurrentLocale) ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
    }

    private void OnLanguageChanged(object sender, SelectionChangedEventArgs e)
    {
        if (CmbLanguage?.SelectedItem is ComboBoxItem item && item.Tag is string locale)
        {
            _text.SetLocale(locale);
            FlowDirection = SupportedLocales.IsRightToLeft(locale) ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            SessionPreferences prev = SessionPreferenceService.Load(_backupFolder);
            SessionPreferenceService.Save(_backupFolder, prev with { PreferredLocale = locale });
            ApplyLabels();
            BindBillCards();
        }
    }

    private async void OnPrevDateClick(object sender, RoutedEventArgs e)
    {
        _selectedDate = _selectedDate.AddDays(-1);
        TxtActiveDate.Text = _selectedDate.ToString("dd MMM yyyy");
        _currentPage = 1;
        await RefreshDashboardAsync();
    }

    private async void OnNextDateClick(object sender, RoutedEventArgs e)
    {
        if (_selectedDate >= DateTime.Now.Date) { return; }
        _selectedDate = _selectedDate.AddDays(1);
        TxtActiveDate.Text = _selectedDate.ToString("dd MMM yyyy");
        _currentPage = 1;
        await RefreshDashboardAsync();
    }

    private async void OnOpeningClick(object sender, RoutedEventArgs e)
    {
        new OpeningBalanceWindow(_text, _db, _user, _selectedDate.ToString("yyyy-MM-dd")) { Owner = this }.ShowDialog();
        await RefreshDashboardAsync();
    }

    private async void OnKhataClick(object sender, RoutedEventArgs e)
    {
        new CustomerKhataWindow(_text, _db, _user) { Owner = this }.ShowDialog();
        await RefreshDashboardAsync();
    }

    private async void OnItemLostFocus(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(TxtAmount.Text)) { return; }
        double? lastRate = await new SqlCipherItemRepository(_db).GetLastRateByNameAsync(TxtItem.Text);
        if (lastRate is > 0) { TxtRate.Text = lastRate.Value.ToString("0.##"); }
    }

    private void OnWindowKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.F1) { SelectMode(0, 0); e.Handled = true; }
        else if (e.Key == Key.F2) { SelectMode(0, 2); e.Handled = true; }
        else if (e.Key == Key.F3) { SelectMode(0, 1); e.Handled = true; }
        else if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.S) { OnSaveClick(sender, e); e.Handled = true; }
        else if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.M) { OnSpeakClick(sender, e); e.Handled = true; }
        else if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.P && _todayBills.Count > 0)
        {
            ShopProfile shop = ShopProfileService.Load(_backupFolder);
            string header = string.IsNullOrWhiteSpace(shop.Phone) ? shop.ShopName : $"{shop.ShopName} ({shop.Phone})";
            MessageBox.Show(new ReceiptFormatter().FormatThermalReceipt(_todayBills[0], header), _text.Get("entry.btn_print"), MessageBoxButton.OK, MessageBoxImage.Information);
            e.Handled = true;
        }
    }

    private void SelectMode(int entryIdx, int modeIdx)
    {
        CmbEntryType.SelectedIndex = entryIdx;
        CmbPaymentMode.SelectedIndex = modeIdx;
        TxtAmount.Focus();
    }

    private async void OnPartyTextChanged(object sender, TextChangedEventArgs e)
    {
        IReadOnlyList<string> matches = await new SqlCipherCustomerRepository(_db).SearchNamesAsync(TxtParty.Text);
        LstPartySuggest.ItemsSource = matches;
        LstPartySuggest.Visibility = matches.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void OnPartySuggestPicked(object sender, SelectionChangedEventArgs e)
    {
        if (LstPartySuggest.SelectedItem is string name)
        {
            TxtParty.Text = name;
            LstPartySuggest.Visibility = Visibility.Collapsed;
            TxtItem.Focus();
        }
    }

    private async void OnItemTextChanged(object sender, TextChangedEventArgs e)
    {
        IReadOnlyList<string> matches = await new SqlCipherItemRepository(_db).SearchItemNamesAsync(TxtItem.Text);
        LstItemSuggest.ItemsSource = matches;
        LstItemSuggest.Visibility = matches.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private async void OnItemSuggestPicked(object sender, SelectionChangedEventArgs e)
    {
        if (LstItemSuggest.SelectedItem is string item)
        {
            TxtItem.Text = item;
            LstItemSuggest.Visibility = Visibility.Collapsed;
            double? lastRate = await new SqlCipherItemRepository(_db).GetLastRateByNameAsync(item);
            if (lastRate is > 0 && string.IsNullOrWhiteSpace(TxtAmount.Text)) { TxtAmount.Text = lastRate.Value.ToString("0.##"); }
            TxtAmount.Focus();
        }
    }

    private async void OnHandsFreeToggled(object sender, RoutedEventArgs e)
    {
        if (ChkHandsFree.IsChecked == true) { await RunHandsFreeLoopAsync(); }
    }

    private async Task RunHandsFreeLoopAsync()
    {
        WindowsSapiSpeechService speech = new();
        while (ChkHandsFree.IsChecked == true && IsVisible)
        {
            TxtBtnSpeak.Text = "Listening...";
            string? spoken = await speech.ListenOnceAsync();
            if (!string.IsNullOrWhiteSpace(spoken))
            {
                TxtQuickInput.Text = spoken;
                await ProcessSmartAiCommandAsync(autoSave: true);
            }
            await Task.Delay(300);
        }
        TxtBtnSpeak.Text = _text.Get("entry.btn_speak");
    }

    private async void OnSpeakClick(object sender, RoutedEventArgs e)
    {
        BtnSpeak.IsEnabled = false;
        TxtBtnSpeak.Text = "Listening...";
        try
        {
            string? spoken = await new WindowsSapiSpeechService().ListenOnceAsync();
            if (string.IsNullOrWhiteSpace(spoken))
            {
                TxtEntryStatus.Text = "Mic/Speech not detected. Please type or check Windows Mic settings.";
                return;
            }
            TxtQuickInput.Text = spoken;
            await ProcessSmartAiCommandAsync(autoSave: ChkHandsFree.IsChecked == true);
        }
        finally
        {
            TxtBtnSpeak.Text = _text.Get("entry.btn_speak");
            BtnSpeak.IsEnabled = true;
        }
    }

    private async void OnParseClick(object sender, RoutedEventArgs e) => await ProcessSmartAiCommandAsync(autoSave: false);

    private async Task ProcessSmartAiCommandAsync(bool autoSave = false)
    {
        SmartAiCommand cmd = ParseQuickEntryUseCase.ParseSmartCommand(TxtQuickInput.Text);
        if (cmd.Intent == AiIntentKind.PrintLastBill && _todayBills.Count > 0)
        {
            ShowBillReceipt(_todayBills[0]);
            return;
        }
        if (cmd.Intent == AiIntentKind.DeleteLastBill && _todayBills.Count > 0)
        {
            await DeleteBillByIdAsync(_todayBills[0].BillId);
            return;
        }
        if (cmd.Intent == AiIntentKind.RecordReturn && _todayBills.Count > 0)
        {
            new ReturnBillWindow(_db, _user, _todayBills[0], _selectedDate.ToString("yyyy-MM-dd")) { Owner = this }.ShowDialog();
            await RefreshDashboardAsync();
            return;
        }
        if (cmd.Intent == AiIntentKind.OpenReports)
        {
            new ReportsWindow(_text, _db, _user, _backupFolder) { Owner = this }.ShowDialog();
            return;
        }
        if (cmd.Intent == AiIntentKind.OpenKhata)
        {
            new CustomerKhataWindow(_text, _db, _user) { Owner = this }.ShowDialog();
            await RefreshDashboardAsync();
            return;
        }
        if (cmd.Intent == AiIntentKind.CustomerHisab && !string.IsNullOrWhiteSpace(cmd.Entry.PartyName))
        {
            new CustomerHistoryWindow(_db, _user, cmd.Entry.PartyName) { Owner = this }.ShowDialog();
            return;
        }

        if (cmd.Intent == AiIntentKind.RecordJama && !string.IsNullOrWhiteSpace(cmd.Entry.PartyName))
        {
            await RecordJamaPaymentAsync(cmd.Entry.PartyName, cmd.Entry.TotalAmount, cmd.Entry.PaymentMode);
            return;
        }

        TxtParty.Text = cmd.Entry.PartyName ?? string.Empty;
        TxtItem.Text = cmd.Entry.ItemName;
        TxtQty.Text = cmd.Entry.Quantity > 1 ? cmd.Entry.Quantity.ToString("0.##") : string.Empty;
        TxtRate.Text = cmd.Entry.UnitRate > 0 ? cmd.Entry.UnitRate.ToString("0.##") : string.Empty;
        TxtDiscount.Text = cmd.Entry.DiscountAmount > 0 ? cmd.Entry.DiscountAmount.ToString("0.##") : string.Empty;
        TxtAmount.Text = cmd.Entry.TotalAmount > 0 ? cmd.Entry.TotalAmount.ToString("0.##") : string.Empty;
        CmbEntryType.SelectedIndex = cmd.Entry.EntryType switch { BillType.Purchase => 1, BillType.Expense => 2, _ => 0 };
        CmbPaymentMode.SelectedIndex = cmd.Entry.PaymentMode switch { PaymentMode.Udhaar => 1, PaymentMode.Upi => 2, _ => 0 };
        if (autoSave && cmd.Entry.TotalAmount > 0) { OnSaveClick(this, new RoutedEventArgs()); }
    }

    private async Task RecordJamaPaymentAsync(string partyName, double amount, PaymentMode mode)
    {
        SqlCipherCustomerRepository custRepo = new(_db);
        Customer cust = await custRepo.GetOrCreateByNameAsync(partyName);
        await custRepo.AddCreditAsync(cust.CustomerId, -amount);
        PaymentMode paidMode = mode == PaymentMode.Upi ? PaymentMode.Upi : PaymentMode.Cash;
        Bill jamaBill = new()
        {
            BillNumber = $"JAM-{DateTime.Now:HHmmss}",
            BillType = BillType.MoneyIn,
            PaymentMode = paidMode,
            PartyId = cust.CustomerId,
            TotalAmount = amount,
            CashAmount = amount,
            UdhaarAmount = 0,
            BillDateLocal = DateTime.Now.ToString("yyyy-MM-dd"),
            CreatedByUserId = _user.UserId,
            OriginDeviceId = Environment.MachineName
        };
        await new SaveBillUseCase(new SqlCipherBillRepository(_db)).ExecuteAsync(jamaBill);
        TxtEntryStatus.Text = $"{cust.Name}: ₹{amount:0.##} Jama ({paidMode})";
        new WindowsSapiSpeechService().SpeakAsync($"{cust.Name} ke {amount:0} rupaye jama ho gaye.");
        TxtQuickInput.Clear();
        await RefreshDashboardAsync();
    }

    private async void OnSaveClick(object sender, RoutedEventArgs e)
    {
        if (!double.TryParse(TxtAmount.Text, out double amount) || amount <= 0)
        {
            TxtEntryStatus.Text = _text.Get("entry.invalid_amount");
            return;
        }
        try
        {
            if (!string.IsNullOrEmpty(_editingBillId))
            {
                Bill? orig = _todayBills.FirstOrDefault(b => b.BillId == _editingBillId);
                await new SqlCipherBillRepository(_db).UpdateTodayBillAmountAsync(_editingBillId, amount);
                if (orig?.PartyId is not null)
                {
                    SqlCipherCustomerRepository custRepo = new(_db);
                    if (orig.PaymentMode == PaymentMode.Udhaar) { await custRepo.AddCreditAsync(orig.PartyId, amount - orig.TotalAmount); }
                    else if (orig.BillType == BillType.MoneyIn) { await custRepo.AddCreditAsync(orig.PartyId, orig.TotalAmount - amount); }
                }
                _editingBillId = null;
                TxtEntryStatus.Text = "Entry modified & moved to top!";
            }
            else
            {
                BillType type = (BillType)((ComboBoxItem)CmbEntryType.SelectedItem).Tag;
                PaymentMode mode = (PaymentMode)((ComboBoxItem)CmbPaymentMode.SelectedItem).Tag;
                if (mode == PaymentMode.Udhaar && string.IsNullOrWhiteSpace(TxtParty.Text))
                {
                    TxtEntryStatus.Text = "Please enter Customer Name for Udhaar entry.";
                    TxtParty.Focus();
                    return;
                }
                double qty = double.TryParse(TxtQty.Text, out double q) && q > 0 ? q : 1;
                RecordEntryUseCase useCase = new(new SaveBillUseCase(new SqlCipherBillRepository(_db)),
                    new SqlCipherCustomerRepository(_db), new SqlCipherItemRepository(_db), new SqlCipherActivityLogRepository(_db));
                await useCase.ExecuteAsync(new RecordEntryRequest(type, mode, TxtParty.Text, TxtItem.Text, qty, "pcs", amount,
                    DateTime.Now.ToString("yyyy-MM-dd"), _user.UserId, Environment.MachineName));
                TxtEntryStatus.Text = _text.Get("entry.saved_ok");
            }
            new WindowsSapiSpeechService().SpeakAsync(TxtEntryStatus.Text);
            TxtQty.Clear();
            TxtRate.Clear();
            TxtDiscount.Clear();
            TxtAmount.Clear();
            _currentPage = 1;
            await RefreshDashboardAsync();
        }
        catch (Exception ex) { TxtEntryStatus.Text = ex.Message; }
    }

    private async void OnCardReturnClick(object sender, RoutedEventArgs e)
    {
        if (sender is not Button btn || btn.Tag is not string billId) { return; }
        Bill? bill = _todayBills.FirstOrDefault(b => b.BillId == billId);
        if (bill is null) { return; }
        new ReturnBillWindow(_db, _user, bill, _selectedDate.ToString("yyyy-MM-dd")) { Owner = this }.ShowDialog();
        await RefreshDashboardAsync();
    }

    private void OnRateMathChanged(object sender, TextChangedEventArgs e)
    {
        if (!double.TryParse(TxtRate.Text, out double rate) || rate <= 0) { return; }
        double qty = double.TryParse(TxtQty.Text, out double q) && q > 0 ? q : 1;
        double disc = double.TryParse(TxtDiscount.Text, out double d) && d > 0 ? d : 0;
        TxtAmount.Text = Math.Max(0, (qty * rate) - disc).ToString("0.##");
    }

    private void OnCardEditClick(object sender, RoutedEventArgs e)
    {
        if (sender is not Button btn || btn.Tag is not string billId) { return; }
        Bill? bill = _todayBills.FirstOrDefault(b => b.BillId == billId);
        if (bill is null) { return; }
        _editingBillId = bill.BillId;
        TxtParty.Text = bill.PartyName ?? string.Empty;
        TxtItem.Text = bill.Items.FirstOrDefault()?.ItemNameSpoken ?? string.Empty;
        TxtAmount.Text = bill.TotalAmount.ToString("0.##");
        TxtEntryStatus.Text = $"Editing {bill.BillNumber} — update amount & click Save.";
        TxtAmount.Focus();
    }

    private void OnCardPrintClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string billId)
        {
            Bill? bill = _todayBills.FirstOrDefault(b => b.BillId == billId);
            if (bill is not null) { ShowBillReceipt(bill); }
        }
    }

    private void ShowBillReceipt(Bill bill)
    {
        ShopProfile shop = ShopProfileService.Load(_backupFolder);
        string header = string.IsNullOrWhiteSpace(shop.Phone) ? shop.ShopName : $"{shop.ShopName} ({shop.Phone})";
        string receipt = new ReceiptFormatter().FormatThermalReceipt(bill, header);
        MessageBox.Show(receipt, _text.Get("entry.btn_print"), MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private async void OnCardDeleteClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string billId) { await DeleteBillByIdAsync(billId); }
    }

    private async Task DeleteBillByIdAsync(string billId)
    {
        Bill? bill = _todayBills.FirstOrDefault(b => b.BillId == billId);
        DayLockAndAdjustmentUseCase dayLock = new(new SqlCipherDayLockRepository(_db), new SqlCipherBillRepository(_db), new SqlCipherActivityLogRepository(_db));
        try
        {
            await dayLock.SoftDeleteTodayBillAsync(billId, DateTime.Now.ToString("yyyy-MM-dd"), _user.UserId, Environment.MachineName);
            if (bill?.PartyId is not null)
            {
                SqlCipherCustomerRepository custRepo = new(_db);
                if (bill.PaymentMode == PaymentMode.Udhaar) { await custRepo.AddCreditAsync(bill.PartyId, -bill.UdhaarAmount); }
                else if (bill.BillType == BillType.MoneyIn) { await custRepo.AddCreditAsync(bill.PartyId, bill.CashAmount); }
            }
            TxtEntryStatus.Text = _text.Get("entry.deleted_ok");
            await RefreshDashboardAsync();
        }
        catch (InvalidOperationException)
        {
            TxtEntryStatus.Text = _text.Get("entry.delete_locked");
        }
    }

    private void OnShopClick(object sender, RoutedEventArgs e) =>
        new ShopProfileWindow(_text, _backupFolder) { Owner = this }.ShowDialog();

    private void OnStaffClick(object sender, RoutedEventArgs e) =>
        new StaffManagementWindow(_text, _db) { Owner = this }.ShowDialog();

    private void OnReportsClick(object sender, RoutedEventArgs e) =>
        new ReportsWindow(_text, _db, _user, _backupFolder) { Owner = this }.ShowDialog();

    private void OnRecoveryKeyClick(object sender, RoutedEventArgs e)
    {
        string keyFile = Path.Combine(_backupFolder, "Recovery_Key.txt");
        if (!File.Exists(keyFile))
        {
            MessageBox.Show("Recovery key file not found yet.", "Recovery Key", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        string phrase = File.ReadLines(keyFile).LastOrDefault(l => !string.IsNullOrWhiteSpace(l)) ?? string.Empty;
        Clipboard.SetText(phrase);
        MessageBox.Show($"Your 24-Word Recovery Key (Copied to Clipboard):\n\n{phrase}\n\nFile: {keyFile}", "Recovery Key", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private async void OnBackupClick(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(_dbPath) || string.IsNullOrEmpty(_backupFolder)) { return; }
        BackupAndSyncUseCase backup = new(new EncryptedBackupService(), new SqlCipherSyncQueueRepository(_db), new SqlCipherActivityLogRepository(_db));
        string saved = await backup.ExportBackupAsync(_dbPath, Path.Combine(_backupFolder, "Backups"), _user.UserId, Environment.MachineName);
        TxtEntryStatus.Text = $"{_text.Get("home.backup_saved")} {saved}";
    }

    private void OnLockClick(object sender, RoutedEventArgs e)
    {
        SessionPreferenceService.ClearUnlock(_backupFolder);
        Close();
    }

    private void OnQuickChipClick(object sender, RoutedEventArgs e)
    {
        if (sender is not Button btn || btn.Tag is not string tag) { return; }
        CmbEntryType.SelectedIndex = tag == "EXPENSE" ? 2 : 0;
        CmbPaymentMode.SelectedIndex = tag switch { "UDHAAR" => 1, "UPI" => 2, _ => 0 };
        TxtAmount.Focus();
    }

    private void OnFilterClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string filter)
        {
            _activeFilter = filter;
            _currentPage = 1;
            BindBillCards();
        }
    }

    private void OnSearchChanged(object sender, TextChangedEventArgs e) { _currentPage = 1; BindBillCards(); }

    private void OnPrevPageClick(object sender, RoutedEventArgs e) { if (_currentPage > 1) { _currentPage--; BindBillCards(); } }

    private void OnNextPageClick(object sender, RoutedEventArgs e) { _currentPage++; BindBillCards(); }

    private async Task RefreshDashboardAsync()
    {
        string activeDate = _selectedDate.ToString("yyyy-MM-dd");
        BusinessSummary summary = await new GetBusinessSummaryUseCase(new SqlCipherSummaryRepository(_db))
            .ExecuteAsync(activeDate, activeDate, _user.Role);
        double todayCashOnly = summary.CashInHand - summary.OpeningBalance - summary.OnlineUpiTotal;
        ValSumCash.Text = $"₹ {summary.CashInHand:0.##}";
        ValSumCashSplit.Text = $"Opening: ₹ {summary.OpeningBalance:0.##}  •  Cash: ₹ {todayCashOnly:0.##}  •  UPI: ₹ {summary.OnlineUpiTotal:0.##}";
        ValSumSales.Text = $"₹ {summary.TotalSales:0.##}";
        ValSumProfit.Text = $"₹ {summary.NetProfit:0.##}";
        ValSumCredit.Text = $"₹ {summary.TotalReceivables:0.##}";

        double totalFlow = summary.TotalSales;
        double paidRatio = totalFlow > 0 ? Math.Clamp(((totalFlow - summary.TotalReceivables) / totalFlow) * 100.0, 0, 100) : 100;
        PrgCashflow.Value = paidRatio;
        TxtCashflowRatio.Text = $"Paid: {paidRatio:0}%  •  Udhaar: {100 - paidRatio:0}%";

        _todayBills = await new SqlCipherBillRepository(_db).GetBillsByDateAsync(activeDate, _user.Role == UserRole.Owner);
        BindBillCards();
    }

    private void BindBillCards()
    {
        string q = TxtSearchBills.Text.Trim();
        string printLbl = _text.Get("entry.btn_print");
        string delLbl = _text.Get("entry.btn_delete");
        Brush green = (Brush)FindResource("SuccessDarkBrush");
        Brush saffron = (Brush)FindResource("BrandPrimaryBrush");
        Brush red = (Brush)FindResource("BrandTilakBrush");

        List<Bill> filtered = _todayBills
            .Where(b => _activeFilter == "ALL"
                || (_activeFilter == "EXPENSE" && b.BillType == BillType.Expense)
                || (_activeFilter == "CASH" && b.PaymentMode == PaymentMode.Cash && b.BillType != BillType.Expense)
                || (_activeFilter == "UPI" && b.PaymentMode == PaymentMode.Upi)
                || (_activeFilter == "UDHAAR" && b.PaymentMode == PaymentMode.Udhaar))
            .Where(b => string.IsNullOrEmpty(q) || b.BillNumber.Contains(q, StringComparison.OrdinalIgnoreCase)
                || (b.PartyName?.Contains(q, StringComparison.OrdinalIgnoreCase) == true)
                || b.BillType.ToString().Contains(q, StringComparison.OrdinalIgnoreCase))
            .ToList();

        int totalPages = Math.Max(1, (int)Math.Ceiling(filtered.Count / (double)PageSize));
        _currentPage = Math.Clamp(_currentPage, 1, totalPages);
        TxtPageInfo.Text = $"Page {_currentPage} / {totalPages}  ({filtered.Count})";
        BtnPrevPage.IsEnabled = _currentPage > 1;
        BtnNextPage.IsEnabled = _currentPage < totalPages;

        LstBillCards.ItemsSource = filtered
            .Skip((_currentPage - 1) * PageSize)
            .Take(PageSize)
            .Select(b =>
            {
                bool isJama = b.BillType == BillType.MoneyIn || b.BillNumber.StartsWith("JAM-", StringComparison.Ordinal);
                bool isReturn = b.BillType == BillType.Adjustment || b.BillNumber.StartsWith("RET-", StringComparison.Ordinal);
                Brush accent = isReturn ? red : (isJama ? green : (b.BillType == BillType.Expense ? red : (b.PaymentMode == PaymentMode.Udhaar ? saffron : green)));
                string typeLbl = isReturn ? "Return (Wapsi)" : (isJama ? "Jama (Paid)" : (b.BillType switch { BillType.Purchase => _text.Get("entry.type_purchase"), BillType.Expense => _text.Get("entry.type_expense"), _ => _text.Get("entry.type_sale") }));
                string modeLbl = isJama ? "Udhaar Recovery" : (b.PaymentMode switch { PaymentMode.Udhaar => _text.Get("entry.mode_udhaar"), PaymentMode.Upi => _text.Get("entry.mode_upi"), _ => _text.Get("entry.mode_cash") });
                string party = string.IsNullOrWhiteSpace(b.PartyName) ? string.Empty : $"  •  {IndicTransliterator.Transliterate(b.PartyName, _text.CurrentLocale)}";
                string item = !isJama && b.Items.Count > 0 ? $" ({b.Items[0].ItemNameSpoken})" : string.Empty;
                string istTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(b.CreatedAtUtc, DateTimeKind.Utc), TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")).ToString("hh:mm tt");
                Visibility modVis = b.RefBillId == "MODIFIED" ? Visibility.Visible : Visibility.Collapsed;
                Visibility retVis = !isReturn && !isJama && b.BillType == BillType.Sale ? Visibility.Visible : Visibility.Collapsed;
                return new BillCardItem(b.BillId, $"{b.BillNumber}  •  ₹ {b.TotalAmount:0.##}{party}", $"{typeLbl} ({modeLbl}){item}  •  {b.BillDateLocal} {istTime}", printLbl, delLbl, accent, modVis, retVis);
            })
            .ToList();
    }
}
