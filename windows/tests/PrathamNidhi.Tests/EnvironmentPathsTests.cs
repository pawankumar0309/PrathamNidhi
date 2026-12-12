using PrathamNidhi.Core.Enums;
using PrathamNidhi.Infrastructure.Database;
using Xunit;

namespace PrathamNidhi.Tests;

public sealed class EnvironmentPathsTests
{
    [Fact]
    public void GetDatabasePath_ReturnsDistinctIsolatedHdbxPathsPerEnvironment()
    {
        string dev = AppEnvironmentPaths.GetDatabasePath(AppEnvironment.Development);
        string test = AppEnvironmentPaths.GetDatabasePath(AppEnvironment.Testing, "run1");
        string staging = AppEnvironmentPaths.GetDatabasePath(AppEnvironment.Staging);
        string prod = AppEnvironmentPaths.GetDatabasePath(AppEnvironment.Production);

        string[] all = [dev, test, staging, prod];
        Assert.Equal(4, all.Distinct(StringComparer.OrdinalIgnoreCase).Count());
        Assert.All(all, p => Assert.EndsWith(".hdbx", p, StringComparison.OrdinalIgnoreCase));
        Assert.Contains("dev", dev, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("staging", staging, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("prod", prod, StringComparison.OrdinalIgnoreCase);
    }
}
