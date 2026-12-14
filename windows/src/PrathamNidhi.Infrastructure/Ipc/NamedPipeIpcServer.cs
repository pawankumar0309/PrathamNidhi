using System.IO.Pipes;
using System.Text;
using PrathamNidhi.Core.Interfaces;

namespace PrathamNidhi.Infrastructure.Ipc;

/// <summary>Zero-port Windows Named Pipe IPC server for local device/process messaging.</summary>
public sealed class NamedPipeIpcServer(string pipeName = "PrathamNidhi_IPC") : ILocalIpcServer
{
    private readonly CancellationTokenSource _cts = new();
    private NamedPipeServerStream? _activeServer;
    private Task? _listenTask;

    public string PipeName { get; } = pipeName;

    public void Start(Func<string, string> requestHandler)
    {
        ArgumentNullException.ThrowIfNull(requestHandler);
        _listenTask = Task.Run(() => ListenLoopAsync(requestHandler, _cts.Token));
    }

    private async Task ListenLoopAsync(Func<string, string> handler, CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                await using NamedPipeServerStream server = new(PipeName, PipeDirection.InOut, 4, PipeTransmissionMode.Byte, PipeOptions.Asynchronous);
                _activeServer = server;
                await server.WaitForConnectionAsync(ct);
                await HandleClientAsync(server, handler, ct);
            }
            catch (OperationCanceledException) { break; }
            catch (ObjectDisposedException) { break; }
            catch { /* keep IPC server alive */ }
            finally { _activeServer = null; }
        }
    }

    private static async Task HandleClientAsync(NamedPipeServerStream server, Func<string, string> handler, CancellationToken ct)
    {
        Encoding utf8 = new UTF8Encoding(false);
        using StreamReader reader = new(server, utf8, leaveOpen: true);
        using StreamWriter writer = new(server, utf8, leaveOpen: true) { AutoFlush = true };
        string? line = await reader.ReadLineAsync(ct);
        if (line is not null)
        {
            await writer.WriteLineAsync(handler(line).AsMemory(), ct);
            await writer.FlushAsync(ct);
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _cts.CancelAsync();
        try { _activeServer?.Dispose(); } catch { /* ignore */ }
        if (_listenTask is not null)
        {
            await Task.WhenAny(_listenTask, Task.Delay(500));
        }
        _cts.Dispose();
    }
}
