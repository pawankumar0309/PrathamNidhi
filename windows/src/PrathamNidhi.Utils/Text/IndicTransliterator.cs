using System.Text;

namespace PrathamNidhi.Utils.Text;

/// <summary>Offline Unicode Brahmic script transliterator across Indian languages and English.</summary>
public static class IndicTransliterator
{
    private static readonly Dictionary<string, int> ScriptOffsets = new(StringComparer.OrdinalIgnoreCase)
    {
        ["hi"] = 0x0900, ["mr"] = 0x0900, ["mwr"] = 0x0900, ["ne"] = 0x0900, ["sa"] = 0x0900,
        ["mai"] = 0x0900, ["doi"] = 0x0900, ["kok"] = 0x0900, ["brx"] = 0x0900,
        ["bn"] = 0x0980, ["as"] = 0x0980,
        ["pa"] = 0x0A00,
        ["gu"] = 0x0A80,
        ["or"] = 0x0B00,
        ["ta"] = 0x0B80,
        ["te"] = 0x0C00,
        ["kn"] = 0x0C80,
        ["ml"] = 0x0D00
    };

    private static readonly Dictionary<int, string> DevanagariToLatin = new()
    {
        [0x05] = "a", [0x06] = "aa", [0x07] = "i", [0x08] = "ee", [0x09] = "u", [0x0A] = "oo", [0x0F] = "e", [0x10] = "ai", [0x13] = "o", [0x14] = "au",
        [0x15] = "k", [0x16] = "kh", [0x17] = "g", [0x18] = "gh", [0x1A] = "ch", [0x1B] = "chh", [0x1C] = "j", [0x1D] = "jh",
        [0x1F] = "t", [0x20] = "th", [0x21] = "d", [0x22] = "dh", [0x23] = "n", [0x24] = "t", [0x25] = "th", [0x26] = "d", [0x27] = "dh", [0x28] = "n",
        [0x2A] = "p", [0x2B] = "ph", [0x2C] = "b", [0x2D] = "bh", [0x2E] = "m", [0x2F] = "y", [0x30] = "r", [0x32] = "l", [0x35] = "v",
        [0x36] = "sh", [0x37] = "sh", [0x38] = "s", [0x39] = "h",
        [0x3E] = "a", [0x3F] = "i", [0x40] = "ee", [0x41] = "u", [0x42] = "oo", [0x47] = "e", [0x48] = "ai", [0x4B] = "o", [0x4C] = "au",
        [0x4D] = "", [0x02] = "n"
    };

    /// <summary>Transliterates Indic text into [targetLocale] script (or Romanized English for 'en').</summary>
    public static string Transliterate(string text, string targetLocale)
    {
        if (string.IsNullOrWhiteSpace(text)) { return text; }
        if (targetLocale.Equals("en", StringComparison.OrdinalIgnoreCase)) { return ToLatin(text); }
        if (!ScriptOffsets.TryGetValue(targetLocale, out int targetBase)) { return text; }

        StringBuilder sb = new(text.Length);
        foreach (char ch in text)
        {
            int srcBase = GetIndicBase(ch);
            if (srcBase > 0 && srcBase != targetBase)
            {
                int offset = ch - srcBase;
                sb.Append(offset is >= 0x01 and <= 0x6F ? (char)(targetBase + offset) : ch);
            }
            else
            {
                sb.Append(ch);
            }
        }
        return sb.ToString();
    }

    private static string ToLatin(string text)
    {
        StringBuilder sb = new(text.Length * 2);
        foreach (char ch in text)
        {
            int srcBase = GetIndicBase(ch);
            if (srcBase <= 0) { sb.Append(ch); continue; }
            int offset = ch - srcBase;
            if (DevanagariToLatin.TryGetValue(offset, out string? roman)) { sb.Append(roman); }
        }
        return sb.Length > 0 ? char.ToUpperInvariant(sb[0]) + sb.ToString()[1..] : text;
    }

    private static int GetIndicBase(char ch) => ch switch
    {
        >= '\u0900' and <= '\u097F' => 0x0900,
        >= '\u0980' and <= '\u09FF' => 0x0980,
        >= '\u0A00' and <= '\u0A7F' => 0x0A00,
        >= '\u0A80' and <= '\u0AFF' => 0x0A80,
        >= '\u0B00' and <= '\u0B7F' => 0x0B00,
        >= '\u0B80' and <= '\u0BFF' => 0x0B80,
        >= '\u0C00' and <= '\u0C7F' => 0x0C00,
        >= '\u0C80' and <= '\u0CFF' => 0x0C80,
        >= '\u0D00' and <= '\u0D7F' => 0x0D00,
        _ => -1
    };
}
