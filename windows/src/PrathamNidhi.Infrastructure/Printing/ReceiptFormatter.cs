using System.Text;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Interfaces;

namespace PrathamNidhi.Infrastructure.Printing;

/// <summary>Generates 58mm/80mm thermal receipts and A4 HTML invoices on demand.</summary>
public sealed class ReceiptFormatter : IReceiptFormatter
{
    public string FormatThermalReceipt(Bill bill, string businessName)
    {
        StringBuilder sb = new();
        sb.AppendLine($"        {businessName}");
        sb.AppendLine("--------------------------------");
        string istTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(bill.CreatedAtUtc, DateTimeKind.Utc), TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")).ToString("hh:mm tt");
        sb.AppendLine($"Bill: {bill.BillNumber}   {bill.BillDateLocal} {istTime}");
        sb.AppendLine($"Type: {bill.BillType}   Mode: {bill.PaymentMode}");
        if (!string.IsNullOrWhiteSpace(bill.PartyName)) { sb.AppendLine($"Party: {bill.PartyName}"); }
        sb.AppendLine("--------------------------------");
        foreach (BillItem item in bill.Items)
        {
            sb.AppendLine($"{item.ItemNameSpoken} x{item.Quantity} {item.Unit}  = Rs.{item.LineTotal:0.##}");
        }
        sb.AppendLine("--------------------------------");
        if (bill.DiscountAmount > 0) { sb.AppendLine($"Discount: -Rs.{bill.DiscountAmount:0.##}"); }
        sb.AppendLine($"TOTAL: Rs.{bill.TotalAmount:0.##}");
        sb.AppendLine("   Thank you!");
        return sb.ToString();
    }

    public string FormatA4HtmlInvoice(Bill bill, string businessName) =>
        $"""
        <!DOCTYPE html><html><body style="font-family:Segoe UI,sans-serif;padding:24px;">
        <h2 style="color:#E65100;">{businessName}</h2>
        <p><b>Bill:</b> {bill.BillNumber} | <b>Date:</b> {bill.BillDateLocal} | <b>Mode:</b> {bill.PaymentMode}</p>
        <table border="1" cellspacing="0" cellpadding="8" style="width:100%;border-collapse:collapse;">
        <tr><th>Item</th><th>Qty</th><th>Unit</th><th>Total</th></tr>
        {string.Join("", bill.Items.Select(i => $"<tr><td>{i.ItemNameSpoken}</td><td>{i.Quantity}</td><td>{i.Unit}</td><td>Rs.{i.LineTotal:0.##}</td></tr>"))}
        </table><h3>Total: Rs.{bill.TotalAmount:0.##}</h3></body></html>
        """;
}
