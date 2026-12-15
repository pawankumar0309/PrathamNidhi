using System.Text.RegularExpressions;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;

namespace PrathamNidhi.Application.UseCases;

/// <summary>Parses Hinglish/Hindi/English quick entry and Smart AI commands (Hisab, Jama, Return/Wapsi, Qty/Rate/Discount, UPI, Cash, Udhaar).</summary>
public static partial class ParseQuickEntryUseCase
{
    public static SmartAiCommand ParseSmartCommand(string? input)
    {
        ParsedEntryPreview entry = Parse(input);
        if (string.IsNullOrWhiteSpace(input)) { return new SmartAiCommand(AiIntentKind.CreateEntry, entry); }

        string lower = input.Trim().ToLowerInvariant();
        if (lower.Contains("print") || lower.Contains("rasid") || lower.Contains("रसीद")) { return new SmartAiCommand(AiIntentKind.PrintLastBill, entry); }
        if (lower.Contains("delete") || lower.Contains("hatao") || lower.Contains("हटा")) { return new SmartAiCommand(AiIntentKind.DeleteLastBill, entry); }
        if (lower.Contains("return") || lower.Contains("wapsi") || lower.Contains("वापसी")) { return new SmartAiCommand(AiIntentKind.RecordReturn, entry); }
        if (lower.Contains("report")) { return new SmartAiCommand(AiIntentKind.OpenReports, entry); }
        if (lower.Contains("khata") && entry.TotalAmount <= 0) { return new SmartAiCommand(AiIntentKind.OpenKhata, entry); }

        bool isHisabQuery = lower.Contains("hisab") || lower.Contains("history") || lower.Contains("kitna");
        if (isHisabQuery && entry.TotalAmount <= 0) { return new SmartAiCommand(AiIntentKind.CustomerHisab, entry); }

        bool isJama = lower.Contains("jama") || lower.Contains("de diya") || lower.Contains("diya") || lower.Contains("vasooli")
            || lower.Contains("જમા") || lower.Contains("આપ્યા") || lower.Contains("জমা") || lower.Contains("जमा");
        if (isJama && entry.TotalAmount > 0 && !string.IsNullOrWhiteSpace(entry.PartyName))
        {
            return new SmartAiCommand(AiIntentKind.RecordJama, entry);
        }

        return new SmartAiCommand(AiIntentKind.CreateEntry, entry);
    }

    public static ParsedEntryPreview Parse(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return new ParsedEntryPreview(BillType.Sale, PaymentMode.Cash, null, string.Empty, 1, "pcs", 0);
        }

        string lower = input.Trim().ToLowerInvariant();
        BillType type = DetectEntryType(lower);
        PaymentMode mode = DetectPaymentMode(lower);
        string? party = ExtractPartyName(input);
        string item = ExtractItemFallback(lower, party);

        double discount = ExtractKeywordAmount(lower, "discount|chhoot|छूट");
        double rate = ExtractKeywordAmount(lower, "rate|bhav|भाव");
        double[] numbers = NumberRegex().Matches(lower).Select(m => double.TryParse(m.Value, out double v) ? v : 0).Where(v => v > 0).ToArray();

        double qty = 1;
        double total = numbers.FirstOrDefault();
        if (rate > 0 && numbers.Length >= 2)
        {
            qty = numbers[0];
            total = Math.Max(0, (qty * rate) - discount);
        }
        else if (discount > 0 && numbers.Length >= 2)
        {
            total = Math.Max(0, numbers[0] - discount);
        }

        return new ParsedEntryPreview(type, mode, party, item, qty, "pcs", total, rate, discount);
    }

    private static double ExtractKeywordAmount(string lower, string keywords)
    {
        Match m = Regex.Match(lower, $@"(\d+(?:\.\d+)?)\s*(?:ke\s*)?(?:{keywords})");
        return m.Success && double.TryParse(m.Groups[1].Value, out double val) ? val : 0;
    }

    private static BillType DetectEntryType(string lower)
    {
        if (lower.Contains("kharid") || lower.Contains("purchase") || lower.Contains("ખરીદ") || lower.Contains("কেনা")) { return BillType.Purchase; }
        if (lower.Contains("kharcha") || lower.Contains("expense") || lower.Contains("tea") || lower.Contains("ખર્ચ") || lower.Contains("খরচ") || lower.Contains("खर्च")) { return BillType.Expense; }
        return BillType.Sale;
    }

    private static PaymentMode DetectPaymentMode(string lower)
    {
        if (lower.Contains("udhaar") || lower.Contains("udhar") || lower.Contains("credit")
            || lower.Contains("બાકી") || lower.Contains("ઉધાર") || lower.Contains("বাকি") || lower.Contains("उधार")) { return PaymentMode.Udhaar; }
        if (lower.Contains("upi") || lower.Contains("online") || lower.Contains("gpay") || lower.Contains("phonepe") || lower.Contains("paytm")) { return PaymentMode.Upi; }
        return PaymentMode.Cash;
    }

    private static string? ExtractPartyName(string raw)
    {
        string[] words = raw.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return words.Length >= 2 && !double.TryParse(words[0], out _) ? words[0] : null;
    }

    private static string ExtractItemFallback(string lower, string? party)
    {
        string[] ignore = ["udhaar", "udhar", "credit", "cash", "upi", "online", "gpay", "phonepe", "paytm", "jama", "de", "diya", "kar", "ka", "ke", "ne", "rate", "bhav", "discount", "return", "wapsi", "hisab", "history", "kitna", "sale", "purchase", "kharid", "kharcha", "expense", "bikri"];
        foreach (string token in lower.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (double.TryParse(token, out _) || ignore.Contains(token)) { continue; }
            if (party is not null && token.Equals(party, StringComparison.OrdinalIgnoreCase)) { continue; }
            return char.ToUpperInvariant(token[0]) + token[1..];
        }
        return "General Item";
    }

    [GeneratedRegex(@"\d+(\.\d+)?")]
    private static partial Regex NumberRegex();
}
