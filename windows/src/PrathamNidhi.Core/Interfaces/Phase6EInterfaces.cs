namespace PrathamNidhi.Core.Interfaces;

/// <summary>Append-only read-only shadow snapshot &amp; 1-second auto-recovery for .hdbx.</summary>
public interface IShadowRecoveryService
{
    Task<string> CaptureSnapshotAsync(string dbPath, string shadowFolder, CancellationToken cancellationToken = default);
    Task<bool> TryRestoreLatestAsync(string dbPath, string shadowFolder, CancellationToken cancellationToken = default);
}

/// <summary>Zero-port Local IPC server (Windows Named Pipes / Android LocalSocket).</summary>
public interface ILocalIpcServer : IAsyncDisposable
{
    string PipeName { get; }
    void Start(Func<string, string> requestHandler);
}

/// <summary>Offline voice-guided TTS readout for visually impaired &amp; hands-busy users.</summary>
public interface ISpeechFeedbackService
{
    void SpeakAsync(string message);
}
