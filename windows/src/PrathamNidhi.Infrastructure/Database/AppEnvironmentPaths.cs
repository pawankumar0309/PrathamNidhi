using PrathamNidhi.Core.Enums;

namespace PrathamNidhi.Infrastructure.Database;

/// <summary>Resolves isolated .hdbx database paths per environment (DEV, TEST, STAGING, PROD).</summary>
public static class AppEnvironmentPaths
{
    public static string GetDatabasePath(AppEnvironment environment, string? testRunId = null)
    {
        string baseDir = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        return environment switch
        {
            AppEnvironment.Development => Path.Combine(baseDir, "PrathamNidhi", "dev", "prathamnidhi_dev.hdbx"),
            AppEnvironment.Staging => Path.Combine(baseDir, "PrathamNidhi", "staging", "prathamnidhi_staging.hdbx"),
            AppEnvironment.Production => Path.Combine(baseDir, "PrathamNidhi", "prod", "prathamnidhi.hdbx"),
            AppEnvironment.Testing => Path.Combine(
                Path.GetTempPath(),
                $"prathamnidhi_test_{(string.IsNullOrWhiteSpace(testRunId) ? Guid.NewGuid().ToString("N") : testRunId)}",
                "prathamnidhi_test.hdbx"),
            _ => throw new ArgumentOutOfRangeException(nameof(environment), environment, "Unsupported environment.")
        };
    }
}
