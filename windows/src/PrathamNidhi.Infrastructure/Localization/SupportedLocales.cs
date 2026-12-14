using PrathamNidhi.Core.Entities;

namespace PrathamNidhi.Infrastructure.Localization;

/// <summary>Central registry of all 24 All-India UI languages (BR-33).</summary>
public static class SupportedLocales
{
    public static IReadOnlyList<LocaleOption> All { get; } =
    [
        new("en", "English"),
        new("hi", "हिंदी (Hindi)"),
        new("mwr", "मारवाड़ी (Marwari)"),
        new("ur", "اردو (Urdu RTL)", IsRtl: true),
        new("mr", "मराठी (Marathi)"),
        new("gu", "ગુજરાતી (Gujarati)"),
        new("pa", "ਪੰਜਾਬੀ (Punjabi)"),
        new("bn", "বাংলা (Bengali)"),
        new("ta", "தமிழ் (Tamil)"),
        new("te", "తెలుగు (Telugu)"),
        new("kn", "ಕನ್ನಡ (Kannada)"),
        new("ml", "മലയാളം (Malayalam)"),
        new("or", "ଓଡ଼ିଆ (Odia)"),
        new("as", "অসমীয়া (Assamese)"),
        new("ne", "नेपाली (Nepali)"),
        new("mai", "मैथिली (Maithili)"),
        new("doi", "डोगरी (Dogri)"),
        new("kok", "कोंकणी (Konkani)"),
        new("sa", "संस्कृतम् (Sanskrit)"),
        new("sd", "सिंधी (Sindhi)"),
        new("ks", "کأشُر (Kashmiri)"),
        new("mni", "ꯃꯩꯇꯩꯂꯣꯟ (Manipuri)"),
        new("brx", "बड़ो (Bodo)"),
        new("sat", "ᱥᱟᱱᱛᱟᱲᱤ (Santali)")
    ];

    public static bool IsRightToLeft(string? localeCode) =>
        All.Any(l => l.Code.Equals(localeCode, StringComparison.OrdinalIgnoreCase) && l.IsRtl);
}
