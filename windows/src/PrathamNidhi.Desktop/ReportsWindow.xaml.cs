using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using PrathamNidhi.Application.UseCases;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;
using PrathamNidhi.Core.Interfaces;
using PrathamNidhi.Infrastructure.Config;
using PrathamNidhi.Infrastructure.Database;
using PrathamNidhi.Infrastructure.Repositories;

namespace PrathamNidhi.Desktop;

public sealed record DailyGraphBar(string LabelText, string StatsText, double PaidWidth, double UdhaarWidth, double ExpenseWidth);
public sealed record PeriodBillRow(string TitleText, string SubText, string AmountText);

public partial class ReportsWindow : Window
{
    private readonly IAppTextService _text;
    private readonly AppDbContext _db;
    private readonly AppUser _user;
    private readonly string _shopFolder;
    private BusinessSummary? _currentSummary;
    private IReadOnlyList<Bill> _rangeBills = [];

    public ReportsWindow(IAppTextService text, AppDbContext db, AppUser user, string shopFolder = "")
    {
        _text = text;
        _db = db;
        _user = user;
        _shopFolder = shopFolder;
        InitializeComponent();
        ApplyLabels();
        SetRange(DateTime.Now.AddDays(-6).ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyy-MM-dd"));
        Loaded += async (_, _) => await LoadSummaryAsync();
    }

    private void ApplyLabels()
    {
        Title = _text.Get("report.title");
        TxtReportTitle.Text = _text.Get("report.title");
        BtnToday.Content = _text.Get("report.today");
        BtnLast7.Content = _text.Get("report.last7");
        BtnMonth.Content = _text.Get("report.month");
        BtnLastMonth.Content = _text.Get("report.last_month");
        BtnFinancialYear.Content = _text.Get("report.fy");
        BtnApply.Content = _text.Get("report.apply");
        LblCash.Text = _text.Get("summary.cash");
        LblSales.Text = _text.Get("summary.sales");
        LblProfit.Text = _text.Get("summary.profit");
        LblCredit.Text = _text.Get("summary.receivables");
        BtnExportExcel.Content = _text.Get("report.export_excel");
        BtnExportPdf.Content = _text.Get("report.export_pdf");
    }

    private void SetRange(string from, string to) { TxtFromDate.Text = from; TxtToDate.Text = to; }

    private async void OnTodayClick(object sender, RoutedEventArgs e)
    {
        string d = DateTime.Now.ToString("yyyy-MM-dd");
        SetRange(d, d);
        await LoadSummaryAsync();
    }

    private async void OnLast7Click(object sender, RoutedEventArgs e)
    {
        SetRange(DateTime.Now.AddDays(-6).ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyy-MM-dd"));
        await LoadSummaryAsync();
    }

    private async void OnMonthClick(object sender, RoutedEventArgs e)
    {
        DateTime now = DateTime.Now;
        SetRange(new DateTime(now.Year, now.Month, 1).ToString("yyyy-MM-dd"), now.ToString("yyyy-MM-dd"));
        await LoadSummaryAsync();
    }

    private async void OnLastMonthClick(object sender, RoutedEventArgs e)
    {
        DateTime prev = DateTime.Now.AddMonths(-1);
        SetRange(new DateTime(prev.Year, prev.Month, 1).ToString("yyyy-MM-dd"), new DateTime(prev.Year, prev.Month, DateTime.DaysInMonth(prev.Year, prev.Month)).ToString("yyyy-MM-dd"));
        await LoadSummaryAsync();
    }

    private async void OnFinancialYearClick(object sender, RoutedEventArgs e)
    {
        DateTime now = DateTime.Now;
        int fyStartYear = now.Month >= 4 ? now.Year : now.Year - 1;
        SetRange($"{fyStartYear}-04-01", $"{fyStartYear + 1}-03-31");
        await LoadSummaryAsync();
    }

    private async void OnApplyClick(object sender, RoutedEventArgs e) => await LoadSummaryAsync();

    private async Task LoadSummaryAsync()
    {
        string from = TxtFromDate.Text.Trim();
        string to = TxtToDate.Text.Trim();
        GetBusinessSummaryUseCase summaryUseCase = new(new SqlCipherSummaryRepository(_db));
        _currentSummary = await summaryUseCase.ExecuteAsync(from, to, _user.Role);
        _rangeBills = await new SqlCipherBillRepository(_db).GetBillsByRangeAsync(from, to, _user.Role == UserRole.Owner);

        ValCash.Text = $"₹ {_currentSummary.CashInHand:0.##}";
        ValCashSplit.Text = $"Cash: ₹ {_currentSummary.CashInHand - _currentSummary.OnlineUpiTotal:0.##}  •  Online: ₹ {_currentSummary.OnlineUpiTotal:0.##}";
        ValSales.Text = $"₹ {_currentSummary.TotalSales:0.##}";
        ValProfit.Text = $"₹ {_currentSummary.NetProfit:0.##}";
        ValCredit.Text = $"₹ {_currentSummary.TotalReceivables:0.##}";

        int paidCount = _rangeBills.Count(b => b.PaymentMode is PaymentMode.Cash or PaymentMode.Upi && b.BillType == BillType.Sale);
        int udhaarCount = _rangeBills.Count(b => b.PaymentMode == PaymentMode.Udhaar);
        int expCount = _rangeBills.Count(b => b.BillType == BillType.Expense);
        TxtCountsSummary.Text = $"Total Entries: {_rangeBills.Count}   •   Paid: {paidCount}   •   Udhaar: {udhaarCount}   •   Expense: {expCount}";

        await UpdateMonthComparisonAsync(summaryUseCase);
        BindGraphAndList();
    }

    private async Task UpdateMonthComparisonAsync(GetBusinessSummaryUseCase summaryUseCase)
    {
        DateTime now = DateTime.Now;
        DateTime prev = now.AddMonths(-1);
        BusinessSummary thisM = await summaryUseCase.ExecuteAsync(new DateTime(now.Year, now.Month, 1).ToString("yyyy-MM-dd"), now.ToString("yyyy-MM-dd"), _user.Role);
        BusinessSummary lastM = await summaryUseCase.ExecuteAsync(new DateTime(prev.Year, prev.Month, 1).ToString("yyyy-MM-dd"), new DateTime(prev.Year, prev.Month, DateTime.DaysInMonth(prev.Year, prev.Month)).ToString("yyyy-MM-dd"), _user.Role);
        if (lastM.TotalSales > 0)
        {
            double pct = ((thisM.TotalSales - lastM.TotalSales) / lastM.TotalSales) * 100.0;
            TxtComparisonBadge.Text = pct >= 0 ? $"▲ +{pct:0.#}% vs Last Month" : $"▼ {pct:0.#}% vs Last Month";
        }
        else { TxtComparisonBadge.Text = $"This Month Sales: ₹ {thisM.TotalSales:0.##}"; }
    }

    private void BindGraphAndList()
    {
        var grouped = _rangeBills.GroupBy(b => b.BillDateLocal).OrderByDescending(g => g.Key).ToList();
        double maxAmt = Math.Max(1.0, grouped.SelectMany(g => new[] { g.Sum(x => x.CashAmount), g.Sum(x => x.UdhaarAmount), g.Where(x => x.BillType == BillType.Expense).Sum(x => x.TotalAmount) }).DefaultIfEmpty(1.0).Max());

        LstGraphBars.ItemsSource = grouped.Select(g =>
        {
            double paid = g.Where(x => x.BillType == BillType.Sale).Sum(x => x.CashAmount);
            double udhaar = g.Sum(x => x.UdhaarAmount);
            double exp = g.Where(x => x.BillType == BillType.Expense).Sum(x => x.TotalAmount);
            return new DailyGraphBar(
                g.Key,
                $"({g.Count()} bills)  Paid ₹{paid:0.##} | Udhaar ₹{udhaar:0.##}",
                Math.Max(4, (paid / maxAmt) * 280),
                Math.Max(4, (udhaar / maxAmt) * 280),
                Math.Max(4, (exp / maxAmt) * 280));
        }).ToList();

        LstPeriodBills.ItemsSource = _rangeBills.Select(b =>
            new PeriodBillRow($"{b.BillNumber} • {b.BillType} ({b.PaymentMode})", b.BillDateLocal, $"₹ {b.TotalAmount:0.##}")).ToList();
    }

    private void OnExportExcelClick(object sender, RoutedEventArgs e)
    {
        if (_currentSummary is null) { return; }
        ShopProfile shop = ShopProfileService.Load(_shopFolder);
        StringBuilder csv = new();
        csv.AppendLine($"{shop.ShopName} — {_text.Get("report.title")}");
        csv.AppendLine($"Period,{TxtFromDate.Text},{TxtToDate.Text}");
        csv.AppendLine("Metric,Amount (INR)");
        csv.AppendLine($"{_text.Get("summary.cash")},{_currentSummary.CashInHand:0.##}");
        csv.AppendLine($"{_text.Get("summary.sales")},{_currentSummary.TotalSales:0.##}");
        csv.AppendLine($"{_text.Get("summary.profit")},{_currentSummary.NetProfit:0.##}");
        csv.AppendLine($"{_text.Get("summary.receivables")},{_currentSummary.TotalReceivables:0.##}");
        csv.AppendLine();
        csv.AppendLine("BillNumber,Date,Type,PaymentMode,Amount");
        foreach (Bill b in _rangeBills) { csv.AppendLine($"{b.BillNumber},{b.BillDateLocal},{b.BillType},{b.PaymentMode},{b.TotalAmount:0.##}"); }

        string path = Path.Combine(Path.GetTempPath(), $"PrathamNidhi_Report_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
        File.WriteAllText(path, csv.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        TxtReportStatus.Text = path;
    }

    private void OnExportPdfClick(object sender, RoutedEventArgs e)
    {
        if (_currentSummary is null) { return; }
        ShopProfile shop = ShopProfileService.Load(_shopFolder);
        string sub = string.Join(" • ", new[] { shop.Phone, shop.Address }.Where(s => !string.IsNullOrWhiteSpace(s)));
        string html = $"""
            <html><body style="font-family:Segoe UI,Arial;padding:32px;" onload="window.print()">
            <h2 style="color:#E65100;margin-bottom:4px;">{shop.ShopName}</h2>
            {(string.IsNullOrEmpty(sub) ? "" : $"<p style='margin-top:0;color:#475569;'>{sub}</p>")}
            <p><b>{_text.Get("report.title")}</b> | Period: <b>{TxtFromDate.Text}</b> to <b>{TxtToDate.Text}</b></p>
            <table border="1" cellspacing="0" cellpadding="10" style="border-collapse:collapse;width:100%;">
            <tr><th>Metric</th><th>Amount (₹)</th></tr>
            <tr><td>{_text.Get("summary.cash")}</td><td>₹ {_currentSummary.CashInHand:0.##}</td></tr>
            <tr><td>{_text.Get("summary.sales")}</td><td>₹ {_currentSummary.TotalSales:0.##}</td></tr>
            <tr><td>{_text.Get("summary.profit")}</td><td>₹ {_currentSummary.NetProfit:0.##}</td></tr>
            <tr><td>{_text.Get("summary.receivables")}</td><td>₹ {_currentSummary.TotalReceivables:0.##}</td></tr>
            </table>
            <h3 style="margin-top:24px;">{_text.Get("report.bills_heading")} ({_rangeBills.Count})</h3>
            <table border="1" cellspacing="0" cellpadding="8" style="border-collapse:collapse;width:100%;">
            <tr><th>Bill #</th><th>Date</th><th>Type</th><th>Mode</th><th>Amount (₹)</th></tr>
            {string.Join("", _rangeBills.Select(b => $"<tr><td>{b.BillNumber}</td><td>{b.BillDateLocal}</td><td>{b.BillType}</td><td>{b.PaymentMode}</td><td>₹ {b.TotalAmount:0.##}</td></tr>"))}
            </table></body></html>
            """;
        string path = Path.Combine(Path.GetTempPath(), $"PrathamNidhi_Report_{DateTime.Now:yyyyMMdd_HHmmss}.html");
        File.WriteAllText(path, html, Encoding.UTF8);
        Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        TxtReportStatus.Text = path;
    }
}
