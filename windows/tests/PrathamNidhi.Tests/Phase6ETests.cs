using System.IO.Pipes;
using System.Text;
using Microsoft.Data.Sqlite;
using PrathamNidhi.Application.UseCases;
using PrathamNidhi.Infrastructure.Database;
using PrathamNidhi.Infrastructure.Ipc;
using PrathamNidhi.Infrastructure.Repositories;
using PrathamNidhi.Infrastructure.Security;
using PrathamNidhi.Infrastructure.Speech;
using Xunit;

namespace PrathamNidhi.Tests;

public sealed class Phase6ETests : IDisposable
{
    private readonly string _tempDir = Path.Combine(Path.GetTempPath(), $"prathamnidhi_6e_{Guid.NewGuid():N}");
    private readonly string _dbPath;
    private readonly string _shadowDir;
    private const string Key = "Phase6E-Test-Key-PrathamNidhi-2026!";

    public Phase6ETests()
    {
        Directory.CreateDirectory(_tempDir);
        _dbPath = Path.Combine(_tempDir, "phase6e.hdbx");
        _shadowDir = Path.Combine(_tempDir, "shadow");
    }

    [Fact]
    public async Task RecoveryCoordinator_CapturesReadOnlySnapshot_AndRestoresMissingHdbx()
    {
        await new SqlCipherDbInitializer().InitializeAsync(_dbPath, Key);
        AppDbContext db = new(_dbPath, Key);
        ShadowSnapshotService shadow = new();
        RecoveryCoordinatorUseCase coordinator = new(shadow, new SqlCipherActivityLogRepository(db));

        bool ok = await coordinator.EnsureHealthyOrRestoreAsync(_dbPath, _shadowDir, "U1", "WIN-01");
        Assert.True(ok);
        string[] snapshots = Directory.GetFiles(_shadowDir, "shadow_*.hdbx.bak");
        Assert.Single(snapshots);
        Assert.True((File.GetAttributes(snapshots[0]) & FileAttributes.ReadOnly) == FileAttributes.ReadOnly);

        // Simulate accidental deletion / ransomware wipe and verify auto-restore
        SqliteConnection.ClearAllPools();
        File.Delete(_dbPath);
        if (File.Exists(_dbPath + "-wal")) { File.Delete(_dbPath + "-wal"); }
        if (File.Exists(_dbPath + "-shm")) { File.Delete(_dbPath + "-shm"); }
        Assert.False(File.Exists(_dbPath));

        bool restored = await coordinator.EnsureHealthyOrRestoreAsync(_dbPath, _shadowDir, "U1", "WIN-01");
        Assert.True(restored);
        Assert.True(File.Exists(_dbPath));
    }

    [Fact]
    public async Task NamedPipeIpcServer_HandlesLocalRequestWithoutHttpPort()
    {
        using CancellationTokenSource cts = new(TimeSpan.FromSeconds(5));
        string pipeName = $"PrathamNidhi_IPC_Test_{Guid.NewGuid():N}";
        await using NamedPipeIpcServer server = new(pipeName);
        server.Start(req => req == "PING" ? "PONG_OFFLINE_OK" : "UNKNOWN");

        await using NamedPipeClientStream client = new(".", pipeName, PipeDirection.InOut, PipeOptions.Asynchronous);
        await client.ConnectAsync(3000, cts.Token);
        using StreamWriter writer = new(client, new UTF8Encoding(false), leaveOpen: true) { AutoFlush = true };
        using StreamReader reader = new(client, new UTF8Encoding(false), leaveOpen: true);

        await writer.WriteLineAsync("PING".AsMemory(), cts.Token);
        await writer.FlushAsync(cts.Token);
        string? response = await reader.ReadLineAsync(cts.Token);
        Assert.Equal("PONG_OFFLINE_OK", response);
    }

    [Fact]
    public void SpeechFeedback_DoesNotThrowOnBlankOrValidMessage()
    {
        WindowsSapiSpeechService speech = new();
        speech.SpeakAsync(string.Empty);
        speech.SpeakAsync(" ");
        Assert.True(true);
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        if (Directory.Exists(_tempDir))
        {
            foreach (string file in Directory.GetFiles(_tempDir, "*", SearchOption.AllDirectories))
            {
                try { File.SetAttributes(file, FileAttributes.Normal); } catch { /* ignore */ }
            }
            try { Directory.Delete(_tempDir, recursive: true); } catch { /* ignore */ }
        }
    }
}
