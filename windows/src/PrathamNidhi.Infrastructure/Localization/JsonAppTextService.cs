using System.Reflection;
using System.Text.Json;
using PrathamNidhi.Core.Interfaces;

namespace PrathamNidhi.Infrastructure.Localization;

/// <summary>Loads centralized messages from embedded i18n/*.json with English fallback.</summary>
public sealed class JsonAppTextService : IAppTextService
{
    private readonly Dictionary<string, string> _fallback;
    private Dictionary<string, string> _active;

    public string CurrentLocale { get; private set; } = "en";

    public JsonAppTextService(string initialLocale = "en")
    {
        _fallback = LoadEmbeddedLocale("en");
        _active = _fallback;
        SetLocale(initialLocale);
    }

    public void SetLocale(string locale)
    {
        string normalized = string.IsNullOrWhiteSpace(locale) ? "en" : locale.Trim().ToLowerInvariant();
        CurrentLocale = normalized;
        _active = normalized == "en" ? _fallback : LoadEmbeddedLocale(normalized);
    }

    public string Get(string key) =>
        _active.TryGetValue(key, out string? value) ? value :
        _fallback.TryGetValue(key, out string? fallback) ? fallback : key;

    private static Dictionary<string, string> LoadEmbeddedLocale(string locale)
    {
        Assembly asm = typeof(JsonAppTextService).Assembly;
        string resourceName = $"PrathamNidhi.Infrastructure.i18n.{locale}.json";
        using Stream? stream = asm.GetManifestResourceStream(resourceName);
        if (stream is null)
        {
            return [];
        }

        return JsonSerializer.Deserialize<Dictionary<string, string>>(stream) ?? [];
    }
}
