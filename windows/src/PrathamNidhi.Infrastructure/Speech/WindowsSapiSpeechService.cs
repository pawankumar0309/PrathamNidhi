using System.Diagnostics;
using System.Reflection;
using PrathamNidhi.Core.Interfaces;

namespace PrathamNidhi.Infrastructure.Speech;

/// <summary>Offline Windows SAPI5 TTS readout and SpeechRecognitionEngine microphone dictation.</summary>
public sealed class WindowsSapiSpeechService : ISpeechFeedbackService
{
    public void SpeakAsync(string message)
    {
        if (string.IsNullOrWhiteSpace(message)) { return; }

        _ = Task.Run(() =>
        {
            try
            {
                if (!OperatingSystem.IsWindows()) { return; }
                Type? sapiType = Type.GetTypeFromProgID("SAPI.SpVoice");
                if (sapiType is null) { return; }
                object? voice = Activator.CreateInstance(sapiType);
                sapiType.InvokeMember("Speak", BindingFlags.InvokeMethod, null, voice, [message, 1]);
            }
            catch { /* gracefully no-op if SAPI unavailable */ }
        });
    }

    /// <summary>Listens to the default microphone offline for up to 6 seconds and returns recognized text.</summary>
    public async Task<string?> ListenOnceAsync(CancellationToken cancellationToken = default)
    {
        if (!OperatingSystem.IsWindows()) { return null; }
        const string psScript = """
            Add-Type -AssemblyName System.Speech
            $rec = New-Object System.Speech.Recognition.SpeechRecognitionEngine
            $rec.LoadGrammar((New-Object System.Speech.Recognition.DictationGrammar))
            $rec.SetInputToDefaultAudioDevice()
            $res = $rec.Recognize([TimeSpan]::FromSeconds(6))
            if ($res -ne $null) { Write-Output $res.Text }
            """;
        try
        {
            ProcessStartInfo psi = new("powershell.exe", $"-NoProfile -NonInteractive -Command \"{psScript.Replace("\r\n", "; ").Replace("\n", "; ")}\"")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using Process? proc = Process.Start(psi);
            if (proc is null) { return null; }
            string output = await proc.StandardOutput.ReadToEndAsync(cancellationToken);
            await proc.WaitForExitAsync(cancellationToken);
            return string.IsNullOrWhiteSpace(output) ? null : output.Trim();
        }
        catch
        {
            return null;
        }
    }
}
