using System.Reflection;
using System.Text.Json;
using PrathamNidhi.Core.Interfaces;
using PrathamNidhi.Utils.Text;

namespace PrathamNidhi.Infrastructure.Localization;

/// <summary>Loads centralized messages from embedded i18n/*.json with smart Indic transliteration &amp; English fallback.</summary>
public sealed class JsonAppTextService : IAppTextService
{
    private readonly Dictionary<string, string> _fallback;
    private readonly Dictionary<string, string> _hindiFallback;
    private Dictionary<string, string> _active;

    public string CurrentLocale { get; private set; } = "en";

    public JsonAppTextService(string initialLocale = "en")
    {
        _fallback = LoadEmbeddedLocale("en");
        _hindiFallback = LoadEmbeddedLocale("hi");
        _active = _fallback;
        SetLocale(initialLocale);
    }

    public void SetLocale(string locale)
    {
        string normalized = string.IsNullOrWhiteSpace(locale) ? "en" : locale.Trim().ToLowerInvariant();
        CurrentLocale = normalized;
        _active = normalized == "en" ? _fallback : LoadEmbeddedLocale(normalized);
    }

    public string Get(string key)
    {
        if (_active.TryGetValue(key, out string? value)) { return value; }
        if (CurrentLocale != "en" && CurrentLocale != "ur" && CurrentLocale != "ks" && _hindiFallback.TryGetValue(key, out string? hiValue))
        {
            string converted = IndicTransliterator.Transliterate(hiValue, CurrentLocale);
            if (!string.IsNullOrWhiteSpace(converted) && converted != hiValue) { return converted; }
        }
        return _fallback.TryGetValue(key, out string? fallback) ? fallback : key;
    }

    private static Dictionary<string, string> LoadEmbeddedLocale(string locale)
    {
        Assembly asm = typeof(JsonAppTextService).Assembly;
        string resourceName = $"PrathamNidhi.Infrastructure.i18n.{locale}.json";
        using Stream? stream = asm.GetManifestResourceStream(resourceName);
        if (stream is null) { return []; }
        return JsonSerializer.Deserialize<Dictionary<string, string>>(stream) ?? [];
    }
}
