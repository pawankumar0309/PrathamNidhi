using System.IO;
using System.Windows;
using System.Windows.Controls;
using PrathamNidhi.Application.UseCases;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;
using PrathamNidhi.Core.Interfaces;
using PrathamNidhi.Infrastructure.Config;
using PrathamNidhi.Infrastructure.Database;
using PrathamNidhi.Infrastructure.Printing;
using PrathamNidhi.Infrastructure.Repositories;
using PrathamNidhi.Infrastructure.Security;
using PrathamNidhi.Infrastructure.Speech;

namespace PrathamNidhi.Desktop;

public sealed record BillCardItem(string BillId, string TitleLine, string SubLine, string PrintLabel, string DeleteLabel);

public partial class DailyEntryWindow : Window
{
    private readonly IAppTextService _text;
    private readonly AppDbContext _db;
    private readonly AppUser _user;
    private readonly string _dbPath;
    private readonly string _backupFolder;
    private IReadOnlyList<Bill> _todayBills = [];

    public DailyEntryWindow(IAppTextService text, AppDbContext db, AppUser user, string dbPath = "", string backupFolder = "")
    {
        _text = text;
        _db = db;
        _user = user;
        _dbPath = dbPath;
        _backupFolder = backupFolder;
        InitializeComponent();
        ApplyLabels();
        Loaded += async (_, _) => await RefreshDashboardAsync();
    }

    private void ApplyLabels()
    {
        Title = _text.Get("entry.window_title");
        TxtOwnerBadge.Text = $"{_user.FullName} ({_user.Role})  •  {DateTime.Now:dd MMM yyyy}";
        bool isOwner = _user.Role == UserRole.Owner;
        BtnKhata.Content = _text.Get("khata.btn");
        BtnShop.Content = _text.Get("shop.btn");
        BtnShop.Visibility = isOwner ? Visibility.Visible : Visibility.Collapsed;
        BtnStaff.Content = _text.Get("staff.btn");
        BtnStaff.Visibility = isOwner ? Visibility.Visible : Visibility.Collapsed;
        CardProfit.Visibility = isOwner ? Visibility.Visible : Visibility.Collapsed;
        BtnReports.Content = _text.Get("entry.btn_reports");
        BtnBackup.Content = _text.Get("home.btn_backup");
        BtnLock.Content = _text.Get("entry.btn_lock");
        LblSumCash.Text = $"💵 {_text.Get("summary.cash")}";
        LblSumSales.Text = $"📈 {_text.Get("summary.sales")}";
        LblSumProfit.Text = $"💰 {_text.Get("summary.profit")}";
        LblSumCredit.Text = $"📋 {_text.Get("summary.receivables")}";
        LblQuick.Text = _text.Get("entry.voice_hint");
        BtnSpeak.Content = _text.Get("entry.btn_speak");
        BtnParse.Content = $"✨ {_text.Get("entry.btn_parse")}";
        LblParty.Text = _text.Get("entry.party_label");
        LblItem.Text = _text.Get("entry.item_label");
        LblAmount.Text = _text.Get("entry.amount_label");
        BtnSaveEntry.Content = _text.Get("entry.btn_save");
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
        CmbPaymentMode.SelectedIndex = 0;
    }

    private void OnLangTapClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string locale)
        {
            _text.SetLocale(locale);
            ApplyLabels();
            BindBillCards();
        }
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
        if (lastRate is > 0) { TxtAmount.Text = lastRate.Value.ToString("0.##"); }
    }

    private void OnSpeakClick(object sender, RoutedEventArgs e)
    {
        new WindowsSapiSpeechService().SpeakAsync(_text.Get("entry.voice_hint"));
        TxtQuickInput.Focus();
    }

    private void OnParseClick(object sender, RoutedEventArgs e)
    {
        ParsedEntryPreview parsed = ParseQuickEntryUseCase.Parse(TxtQuickInput.Text);
        TxtParty.Text = parsed.PartyName ?? string.Empty;
        TxtItem.Text = parsed.ItemName;
        TxtAmount.Text = parsed.TotalAmount > 0 ? parsed.TotalAmount.ToString("0.##") : string.Empty;
        CmbEntryType.SelectedIndex = parsed.EntryType switch { BillType.Purchase => 1, BillType.Expense => 2, _ => 0 };
        CmbPaymentMode.SelectedIndex = parsed.PaymentMode == PaymentMode.Udhaar ? 1 : 0;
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
            BillType type = (BillType)((ComboBoxItem)CmbEntryType.SelectedItem).Tag;
            PaymentMode mode = (PaymentMode)((ComboBoxItem)CmbPaymentMode.SelectedItem).Tag;
            RecordEntryUseCase useCase = new(new SaveBillUseCase(new SqlCipherBillRepository(_db)),
                new SqlCipherCustomerRepository(_db), new SqlCipherItemRepository(_db), new SqlCipherActivityLogRepository(_db));
            await useCase.ExecuteAsync(new RecordEntryRequest(type, mode, TxtParty.Text, TxtItem.Text, 1, "pcs", amount,
                DateTime.Now.ToString("yyyy-MM-dd"), _user.UserId, Environment.MachineName));
            TxtEntryStatus.Text = _text.Get("entry.saved_ok");
            new WindowsSapiSpeechService().SpeakAsync(TxtEntryStatus.Text);
            TxtAmount.Clear();
            await RefreshDashboardAsync();
        }
        catch (Exception ex) { TxtEntryStatus.Text = ex.Message; }
    }

    private void OnCardPrintClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string billId)
        {
            Bill? bill = _todayBills.FirstOrDefault(b => b.BillId == billId);
            if (bill is null) { return; }
            ShopProfile shop = ShopProfileService.Load(_backupFolder);
            string header = string.IsNullOrWhiteSpace(shop.Phone) ? shop.ShopName : $"{shop.ShopName} ({shop.Phone})";
            string receipt = new ReceiptFormatter().FormatThermalReceipt(bill, header);
            MessageBox.Show(receipt, _text.Get("entry.btn_print"), MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private async void OnCardDeleteClick(object sender, RoutedEventArgs e)
    {
        if (sender is not Button btn || btn.Tag is not string billId) { return; }
        DayLockAndAdjustmentUseCase dayLock = new(new SqlCipherDayLockRepository(_db), new SqlCipherBillRepository(_db), new SqlCipherActivityLogRepository(_db));
        try
        {
            await dayLock.SoftDeleteTodayBillAsync(billId, DateTime.Now.ToString("yyyy-MM-dd"), _user.UserId, Environment.MachineName);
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

    private async void OnBackupClick(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(_dbPath) || string.IsNullOrEmpty(_backupFolder)) { return; }
        BackupAndSyncUseCase backup = new(new EncryptedBackupService(), new SqlCipherSyncQueueRepository(_db), new SqlCipherActivityLogRepository(_db));
        string saved = await backup.ExportBackupAsync(_dbPath, Path.Combine(_backupFolder, "Backups"), _user.UserId, Environment.MachineName);
        TxtEntryStatus.Text = $"{_text.Get("home.backup_saved")} {saved}";
    }

    private void OnLockClick(object sender, RoutedEventArgs e) => Close();

    private void OnSearchChanged(object sender, TextChangedEventArgs e) => BindBillCards();

    private async Task RefreshDashboardAsync()
    {
        string today = DateTime.Now.ToString("yyyy-MM-dd");
        BusinessSummary summary = await new GetBusinessSummaryUseCase(new SqlCipherSummaryRepository(_db))
            .ExecuteAsync(today, today, _user.Role);
        ValSumCash.Text = $"₹ {summary.CashInHand:0.##}";
        ValSumSales.Text = $"₹ {summary.TotalSales:0.##}";
        ValSumProfit.Text = $"₹ {summary.NetProfit:0.##}";
        ValSumCredit.Text = $"₹ {summary.TotalReceivables:0.##}";
        _todayBills = await new SqlCipherBillRepository(_db).GetBillsByDateAsync(today, _user.Role == UserRole.Owner);
        BindBillCards();
    }

    private void BindBillCards()
    {
        string q = TxtSearchBills.Text.Trim();
        string printLbl = _text.Get("entry.btn_print");
        string delLbl = _text.Get("entry.btn_delete");
        LstBillCards.ItemsSource = _todayBills
            .Where(b => string.IsNullOrEmpty(q) || b.BillNumber.Contains(q, StringComparison.OrdinalIgnoreCase) || b.BillType.ToString().Contains(q, StringComparison.OrdinalIgnoreCase))
            .Select(b => new BillCardItem(b.BillId, $"{b.BillNumber}  •  ₹ {b.TotalAmount:0.##}", $"{b.BillType} ({b.PaymentMode})  •  {b.BillDateLocal}", printLbl, delLbl))
            .ToList();
    }
}
