using System.Reflection;
using PrathamNidhi.Core.Interfaces;

namespace PrathamNidhi.Infrastructure.Speech;

/// <summary>Offline Windows SAPI5 TTS readout (zero external NuGet dependencies).</summary>
public sealed class WindowsSapiSpeechService : ISpeechFeedbackService
{
    public void SpeakAsync(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            return;
        }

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
}
