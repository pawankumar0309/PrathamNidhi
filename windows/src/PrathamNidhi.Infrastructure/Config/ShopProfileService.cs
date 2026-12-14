using System.IO;
using System.Text.Json;

namespace PrathamNidhi.Infrastructure.Config;

public sealed record ShopProfile(string ShopName, string Phone, string Address);

/// <summary>Reads and persists the shopkeeper's custom Shop Name, Phone, and Address locally.</summary>
public static class ShopProfileService
{
    private static readonly JsonSerializerOptions JsonOpts = new() { WriteIndented = true };

    public static ShopProfile Load(string folder)
    {
        if (string.IsNullOrWhiteSpace(folder)) { return new ShopProfile("PrathamNidhi", string.Empty, string.Empty); }
        string path = Path.Combine(folder, "shop_profile.json");
        if (!File.Exists(path)) { return new ShopProfile("PrathamNidhi", string.Empty, string.Empty); }
        return JsonSerializer.Deserialize<ShopProfile>(File.ReadAllText(path))
            ?? new ShopProfile("PrathamNidhi", string.Empty, string.Empty);
    }

    public static void Save(string folder, ShopProfile profile)
    {
        Directory.CreateDirectory(folder);
        string path = Path.Combine(folder, "shop_profile.json");
        File.WriteAllText(path, JsonSerializer.Serialize(profile, JsonOpts));
    }
}
