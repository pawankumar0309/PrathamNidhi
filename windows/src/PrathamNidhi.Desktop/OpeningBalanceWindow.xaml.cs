using System.Windows;
using PrathamNidhi.Application.UseCases;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;
using PrathamNidhi.Core.Interfaces;
using PrathamNidhi.Infrastructure.Database;
using PrathamNidhi.Infrastructure.Repositories;

namespace PrathamNidhi.Desktop;

public partial class OpeningBalanceWindow : Window
{
    private readonly AppDbContext _db;
    private readonly AppUser _user;
    private readonly string _targetDate;

    public OpeningBalanceWindow(IAppTextService text, AppDbContext db, AppUser user, string targetDate)
    {
        _db = db;
        _user = user;
        _targetDate = targetDate;
        InitializeComponent();
        Title = text.Get("opening.title");
        TxtTitle.Text = text.Get("opening.title");
    }

    private void OnTypeChanged(object sender, RoutedEventArgs e)
    {
        if (PanelParty is not null)
        {
            PanelParty.Visibility = RbUdhaar.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        }
    }

    private async void OnSaveClick(object sender, RoutedEventArgs e)
    {
        if (!double.TryParse(TxtAmount.Text.Trim(), out double amount) || amount <= 0)
        {
            TxtStatus.Text = "Please enter an amount greater than 0.";
            return;
        }

        SaveBillUseCase saveBill = new(new SqlCipherBillRepository(_db));
        if (RbCash.IsChecked == true)
        {
            await saveBill.ExecuteAsync(new Bill
            {
                BillNumber = $"OPN-{DateTime.Now:HHmmss}",
                BillType = BillType.MoneyIn,
                PaymentMode = PaymentMode.Cash,
                TotalAmount = amount,
                CashAmount = amount,
                UdhaarAmount = 0,
                BillDateLocal = _targetDate,
                CreatedByUserId = _user.UserId,
                OriginDeviceId = Environment.MachineName
            });
        }
        else
        {
            string party = string.IsNullOrWhiteSpace(TxtUdhaarParty.Text) ? "Old Udhaar" : TxtUdhaarParty.Text.Trim();
            RecordEntryUseCase record = new(saveBill, new SqlCipherCustomerRepository(_db),
                new SqlCipherItemRepository(_db), new SqlCipherActivityLogRepository(_db));
            await record.ExecuteAsync(new RecordEntryRequest(BillType.Sale, PaymentMode.Udhaar, party, "Opening Udhaar", 1, "pcs",
                amount, _targetDate, _user.UserId, Environment.MachineName));
        }
        Close();
    }
}
