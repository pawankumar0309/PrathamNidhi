using System.IO;
using System.Text.Json;

namespace PrathamNidhi.Infrastructure.Config;

public sealed record SessionPreferences(
    string PreferredLocale = "en",
    bool KeepUnlockedToday = true,
    string UnlockedDateLocal = "",
    string LastUserId = "");

/// <summary>Persists user language and "Stay Unlocked Today" session state locally.</summary>
public static class SessionPreferenceService
{
    private static readonly JsonSerializerOptions JsonOpts = new() { WriteIndented = true };

    public static SessionPreferences Load(string folder)
    {
        if (string.IsNullOrWhiteSpace(folder)) { return new SessionPreferences(); }
        string path = Path.Combine(folder, "session_prefs.json");
        if (!File.Exists(path)) { return new SessionPreferences(); }
        return JsonSerializer.Deserialize<SessionPreferences>(File.ReadAllText(path)) ?? new SessionPreferences();
    }

    public static void Save(string folder, SessionPreferences prefs)
    {
        if (string.IsNullOrWhiteSpace(folder)) { return; }
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "session_prefs.json"), JsonSerializer.Serialize(prefs, JsonOpts));
    }

    public static bool IsUnlockedToday(string folder, string todayLocal)
    {
        SessionPreferences p = Load(folder);
        return p.KeepUnlockedToday && p.UnlockedDateLocal == todayLocal && !string.IsNullOrWhiteSpace(p.LastUserId);
    }

    public static void ClearUnlock(string folder)
    {
        SessionPreferences p = Load(folder);
        Save(folder, p with { UnlockedDateLocal = string.Empty });
    }
}
