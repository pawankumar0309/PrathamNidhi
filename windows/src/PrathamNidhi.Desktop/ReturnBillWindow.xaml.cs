using System.Windows;
using PrathamNidhi.Application.UseCases;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;
using PrathamNidhi.Infrastructure.Database;
using PrathamNidhi.Infrastructure.Repositories;

namespace PrathamNidhi.Desktop;

public partial class ReturnBillWindow : Window
{
    private readonly AppDbContext _db;
    private readonly AppUser _user;
    private readonly Bill _originalBill;
    private readonly string _currentDate;

    public ReturnBillWindow(AppDbContext db, AppUser user, Bill originalBill, string currentDate)
    {
        _db = db;
        _user = user;
        _originalBill = originalBill;
        _currentDate = currentDate;
        InitializeComponent();
        TxtTitle.Text = $"Return / Wapsi ({originalBill.BillNumber})";
        string party = string.IsNullOrWhiteSpace(originalBill.PartyName) ? "Walk-in" : originalBill.PartyName;
        TxtBillInfo.Text = $"Original: ₹ {originalBill.TotalAmount:0.##} ({originalBill.PaymentMode}) • {party}";
        TxtReturnAmount.Text = originalBill.TotalAmount.ToString("0.##");
    }

    private async void OnConfirmReturnClick(object sender, RoutedEventArgs e)
    {
        if (!double.TryParse(TxtReturnAmount.Text.Trim(), out double retAmt) || retAmt <= 0 || retAmt > _originalBill.TotalAmount)
        {
            TxtStatus.Text = $"Enter a valid return amount between 1 and {_originalBill.TotalAmount:0.##}.";
            return;
        }

        Bill returnBill = new()
        {
            BillNumber = $"RET-{DateTime.Now:HHmmss}",
            BillType = BillType.Adjustment,
            PaymentMode = _originalBill.PaymentMode,
            PartyId = _originalBill.PartyId,
            TotalAmount = retAmt,
            CashAmount = _originalBill.PaymentMode is PaymentMode.Cash or PaymentMode.Upi ? retAmt : 0,
            UdhaarAmount = _originalBill.PaymentMode == PaymentMode.Udhaar ? retAmt : 0,
            RefBillId = _originalBill.BillId,
            BillDateLocal = _currentDate,
            CreatedByUserId = _user.UserId,
            OriginDeviceId = Environment.MachineName,
            Items = [new BillItem { ItemNameSpoken = TxtReason.Text.Trim(), Quantity = 1, Unit = "pcs", UnitRate = retAmt, LineTotal = retAmt }]
        };

        await new SaveBillUseCase(new SqlCipherBillRepository(_db)).ExecuteAsync(returnBill);
        if (_originalBill.PaymentMode == PaymentMode.Udhaar && !string.IsNullOrWhiteSpace(_originalBill.PartyId))
        {
            await new SqlCipherCustomerRepository(_db).AddCreditAsync(_originalBill.PartyId, -retAmt);
        }
        Close();
    }
}
