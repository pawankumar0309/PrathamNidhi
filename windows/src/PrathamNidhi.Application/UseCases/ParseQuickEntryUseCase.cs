using System.Text.RegularExpressions;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;

namespace PrathamNidhi.Application.UseCases;

/// <summary>Parses Hinglish/Hindi/English quick entry text like 'Rahul 500 chai udhaar'.</summary>
public static partial class ParseQuickEntryUseCase
{
    public static ParsedEntryPreview Parse(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return new ParsedEntryPreview(BillType.Sale, PaymentMode.Cash, null, string.Empty, 1, "pcs", 0);
        }

        string lower = input.Trim().ToLowerInvariant();
        BillType type = DetectEntryType(lower);
        PaymentMode mode = DetectPaymentMode(lower);
        double amount = ExtractFirstNumber(lower);
        string? party = ExtractPartyName(input);
        string item = ExtractItemFallback(lower, party);
        return new ParsedEntryPreview(type, mode, party, item, 1, "pcs", amount);
    }

    private static BillType DetectEntryType(string lower)
    {
        if (lower.Contains("kharid") || lower.Contains("purchase")) { return BillType.Purchase; }
        if (lower.Contains("kharcha") || lower.Contains("expense") || lower.Contains("tea")) { return BillType.Expense; }
        return BillType.Sale;
    }

    private static PaymentMode DetectPaymentMode(string lower) =>
        lower.Contains("udhaar") || lower.Contains("udhar") || lower.Contains("credit")
            ? PaymentMode.Udhaar
            : PaymentMode.Cash;

    private static double ExtractFirstNumber(string text)
    {
        Match m = NumberRegex().Match(text);
        return m.Success && double.TryParse(m.Value, out double val) ? val : 0;
    }

    private static string? ExtractPartyName(string raw)
    {
        string[] words = raw.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return words.Length >= 2 && !double.TryParse(words[0], out _) ? words[0] : null;
    }

    private static string ExtractItemFallback(string lower, string? party)
    {
        string[] ignore = ["udhaar", "udhar", "credit", "cash", "sale", "purchase", "kharid", "kharcha", "expense", "bikri"];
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
