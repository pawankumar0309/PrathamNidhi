namespace PrathamNidhi.Core.Entities;

/// <summary>GIGW 3.0 / WCAG 2.1 AA accessibility preferences.</summary>
public sealed class AccessibilitySettings
{
    public double FontScale { get; set; } = 1.0;
    public bool HighContrast { get; set; }
    public bool VoiceGuidedMode { get; set; }
    public bool ReduceMotion { get; set; }
}

/// <summary>24 All-India supported UI locales (English + Marwari + 22 8th-Schedule languages).</summary>
public sealed record LocaleOption(string Code, string DisplayName, bool IsRtl = false);

/// <summary>Encrypted SyncQueue item with deterministic ordering.</summary>
public sealed class SyncQueueItem
{
    public string QueueId { get; init; } = Guid.NewGuid().ToString("N");
    public required byte[] PayloadCipher { get; init; }
    public long LogicalClock { get; init; }
    public required string OriginDeviceId { get; init; }
    public int RetryCount { get; set; }
    public string Status { get; set; } = "PENDING";
    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;
}
