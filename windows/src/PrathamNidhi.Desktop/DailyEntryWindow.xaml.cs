using System.Windows;
using System.Windows.Controls;
using PrathamNidhi.Application.UseCases;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;
using PrathamNidhi.Core.Interfaces;
using PrathamNidhi.Infrastructure.Database;
using PrathamNidhi.Infrastructure.Printing;
using PrathamNidhi.Infrastructure.Repositories;
using PrathamNidhi.Infrastructure.Speech;

namespace PrathamNidhi.Desktop;

public partial class DailyEntryWindow : Window
{
    private readonly IAppTextService _text;
    private readonly AppDbContext _db;
    private readonly AppUser _user;
    private IReadOnlyList<Bill> _todayBills = [];

    public DailyEntryWindow(IAppTextService text, AppDbContext db, AppUser user)
    {
        _text = text;
        _db = db;
        _user = user;
        InitializeComponent();
        ApplyLabels();
        Loaded += async (_, _) => await RefreshDashboardAsync();
    }

    private void ApplyLabels()
    {
        Title = _text.Get("entry.window_title");
        LblSumCash.Text = _text.Get("summary.cash");
        LblSumSales.Text = _text.Get("summary.sales");
        LblSumProfit.Text = _text.Get("summary.profit");
        LblSumCredit.Text = _text.Get("summary.receivables");
        LblQuick.Text = _text.Get("entry.quick_label");
        BtnParse.Content = _text.Get("entry.btn_parse");
        LblParty.Text = _text.Get("entry.party_label");
        LblItem.Text = _text.Get("entry.item_label");
        LblAmount.Text = _text.Get("entry.amount_label");
        BtnSaveEntry.Content = _text.Get("entry.btn_save");
        BtnPrintReceipt.Content = _text.Get("entry.btn_print");
        PopulateDropdowns();
    }

    private void PopulateDropdowns()
    {
        CmbEntryType.Items.Add(new ComboBoxItem { Content = _text.Get("entry.type_sale"), Tag = BillType.Sale });
        CmbEntryType.Items.Add(new ComboBoxItem { Content = _text.Get("entry.type_purchase"), Tag = BillType.Purchase });
        CmbEntryType.Items.Add(new ComboBoxItem { Content = _text.Get("entry.type_expense"), Tag = BillType.Expense });
        CmbEntryType.SelectedIndex = 0;

        CmbPaymentMode.Items.Add(new ComboBoxItem { Content = _text.Get("entry.mode_cash"), Tag = PaymentMode.Cash });
        CmbPaymentMode.Items.Add(new ComboBoxItem { Content = _text.Get("entry.mode_udhaar"), Tag = PaymentMode.Udhaar });
        CmbPaymentMode.SelectedIndex = 0;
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

    private void OnPrintClick(object sender, RoutedEventArgs e)
    {
        int idx = LstTodayBills.SelectedIndex >= 0 ? LstTodayBills.SelectedIndex : 0;
        if (_todayBills.Count == 0 || idx >= _todayBills.Count)
        {
            TxtEntryStatus.Text = _text.Get("entry.select_to_print");
            return;
        }
        string receipt = new ReceiptFormatter().FormatThermalReceipt(_todayBills[idx], _text.Get("brand.name"));
        MessageBox.Show(receipt, _text.Get("entry.btn_print"), MessageBoxButton.OK, MessageBoxImage.Information);
    }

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
        LstTodayBills.ItemsSource = _todayBills.Select(b => $"{b.BillNumber}  •  {b.BillType} ({b.PaymentMode})  •  ₹{b.TotalAmount:0.##}").ToList();
    }
}
