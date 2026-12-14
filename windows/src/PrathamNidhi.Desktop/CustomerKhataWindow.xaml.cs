using System.Windows;
using System.Windows.Controls;
using PrathamNidhi.Application.UseCases;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;
using PrathamNidhi.Core.Interfaces;
using PrathamNidhi.Infrastructure.Database;
using PrathamNidhi.Infrastructure.Repositories;
using PrathamNidhi.Utils.Text;

namespace PrathamNidhi.Desktop;

public sealed record KhataRowItem(string CustomerId, string NameText, string BalanceText, string JamaLabel, Visibility JamaVisibility);

public partial class CustomerKhataWindow : Window
{
    private readonly IAppTextService _text;
    private readonly AppDbContext _db;
    private readonly AppUser _user;
    private IReadOnlyList<Customer> _customers = [];

    public CustomerKhataWindow(IAppTextService text, AppDbContext db, AppUser user)
    {
        _text = text;
        _db = db;
        _user = user;
        InitializeComponent();
        Title = _text.Get("khata.title");
        TxtTitle.Text = _text.Get("khata.title");
        Loaded += async (_, _) => await RefreshAsync();
    }

    private async Task RefreshAsync()
    {
        _customers = await new SqlCipherCustomerRepository(_db).GetReceivablesAsync();
        string jamaLbl = _text.Get("khata.btn_jama");
        LstCustomers.ItemsSource = _customers
            .Select(c =>
            {
                string bal = c.UdhaarBalance > 0 ? $"Pending Udhaar: ₹ {c.UdhaarBalance:0.##}" : "Settled (₹ 0)";
                Visibility vis = c.UdhaarBalance > 0 ? Visibility.Visible : Visibility.Collapsed;
                return new KhataRowItem(c.CustomerId, IndicTransliterator.Transliterate(c.Name, _text.CurrentLocale), bal, jamaLbl, vis);
            })
            .ToList();
        TxtStatus.Text = _customers.Count == 0 ? _text.Get("khata.empty") : string.Empty;
    }

    private void OnHisabClick(object sender, RoutedEventArgs e)
    {
        if (sender is not Button btn || btn.Tag is not string customerId) { return; }
        Customer? cust = _customers.FirstOrDefault(c => c.CustomerId == customerId);
        if (cust is not null) { new CustomerHistoryWindow(_db, _user, cust.Name) { Owner = this }.ShowDialog(); }
    }

    private async void OnJamaClick(object sender, RoutedEventArgs e)
    {
        if (sender is not Button btn || btn.Tag is not string customerId) { return; }
        Customer? cust = _customers.FirstOrDefault(c => c.CustomerId == customerId);
        if (cust is null || cust.UdhaarBalance <= 0) { return; }

        SqlCipherCustomerRepository custRepo = new(_db);
        await custRepo.AddCreditAsync(cust.CustomerId, -cust.UdhaarBalance);

        Bill jamaBill = new()
        {
            BillNumber = $"JAM-{DateTime.Now:HHmmss}",
            BillType = BillType.GallaIn,
            PaymentMode = PaymentMode.Cash,
            PartyId = cust.CustomerId,
            TotalAmount = cust.UdhaarBalance,
            CashAmount = cust.UdhaarBalance,
            UdhaarAmount = 0,
            BillDateLocal = DateTime.Now.ToString("yyyy-MM-dd"),
            CreatedByUserId = _user.UserId,
            OriginDeviceId = Environment.MachineName
        };
        await new SaveBillUseCase(new SqlCipherBillRepository(_db)).ExecuteAsync(jamaBill);
        TxtStatus.Text = _text.Get("khata.jama_ok");
        await RefreshAsync();
    }
}
