using System.Windows;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;
using PrathamNidhi.Infrastructure.Database;
using PrathamNidhi.Infrastructure.Repositories;
using PrathamNidhi.Infrastructure.Speech;

namespace PrathamNidhi.Desktop;

public sealed record HistoryRowItem(string TitleText, string DateText, string AmountText);

public partial class CustomerHistoryWindow : Window
{
    private readonly AppDbContext _db;
    private readonly AppUser _user;
    private readonly string _customerName;

    public CustomerHistoryWindow(AppDbContext db, AppUser user, string customerName)
    {
        _db = db;
        _user = user;
        _customerName = customerName.Trim();
        InitializeComponent();
        Loaded += async (_, _) => await LoadHistoryAsync();
    }

    private async Task LoadHistoryAsync()
    {
        Customer customer = await new SqlCipherCustomerRepository(_db).GetOrCreateByNameAsync(_customerName);
        IReadOnlyList<Bill> bills = await new SqlCipherBillRepository(_db)
            .GetBillsByPartyIdAsync(customer.CustomerId, _user.Role == UserRole.Owner);

        double totalSupply = bills.Where(b => b.BillType == BillType.Sale).Sum(b => b.TotalAmount);
        double totalPaid = bills.Sum(b => b.CashAmount);

        TxtCustomerTitle.Text = $"{customer.Name} — Complete Hisab";
        ValSupply.Text = $"₹ {totalSupply:0.##}";
        ValPaid.Text = $"₹ {totalPaid:0.##}";
        ValBalance.Text = $"₹ {customer.UdhaarBalance:0.##}";

        TimeZoneInfo ist = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        LstHistory.ItemsSource = bills.Select(b =>
        {
            string label = b.BillType == BillType.GallaIn || b.BillNumber.StartsWith("JAM-", StringComparison.Ordinal)
                ? "Payment Received (Jama)" : $"{b.BillType} ({b.PaymentMode})";
            string time = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(b.CreatedAtUtc, DateTimeKind.Utc), ist).ToString("hh:mm tt");
            return new HistoryRowItem($"{b.BillNumber}  •  {label}", $"{b.BillDateLocal} • {time}", $"₹ {b.TotalAmount:0.##}");
        }).ToList();

        new WindowsSapiSpeechService().SpeakAsync($"{customer.Name} ka kul baaki udhaar {customer.UdhaarBalance:0} rupaye hai.");
    }
}
