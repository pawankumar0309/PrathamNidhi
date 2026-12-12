using PrathamNidhi.Infrastructure.Localization;
using Xunit;

namespace PrathamNidhi.Tests;

public sealed class AppTextServiceTests
{
    [Fact]
    public void Get_ReturnsEnglishAndHindiFromCentralJsonWithFallback()
    {
        JsonAppTextService text = new("en");
        Assert.Contains("Phase 6A Foundation Ready", text.Get("phase6a.ready_body"));

        text.SetLocale("hi");
        Assert.Contains("Phase 6A तैयार है", text.Get("phase6a.ready_body"));

        // Unknown locale falls back safely to English
        text.SetLocale("unknown");
        Assert.Contains("Phase 6A Foundation Ready", text.Get("phase6a.ready_body"));
    }
}
