using PrathamNidhi.Infrastructure.Localization;
using Xunit;

namespace PrathamNidhi.Tests;

public sealed class AppTextServiceTests
{
    [Fact]
    public void Get_ReturnsEnglishAndHindiFromCentralJsonWithFallback()
    {
        JsonAppTextService text = new("en");
        Assert.Contains("Everything is set up and ready", text.Get("phase6a.ready_body"));
        Assert.Equal("Get Started", text.Get("cta.get_started"));

        text.SetLocale("hi");
        Assert.Contains("सब कुछ तैयार है", text.Get("phase6a.ready_body"));
        Assert.Equal("शुरू करें", text.Get("cta.get_started"));

        // Unknown locale falls back safely to English
        text.SetLocale("unknown");
        Assert.Contains("Everything is set up and ready", text.Get("phase6a.ready_body"));
    }

    [Fact]
    public void All24SupportedLocales_LoadEmbeddedJsonResources()
    {
        Assert.Equal(24, SupportedLocales.All.Count);
        JsonAppTextService text = new("en");
        foreach (var locale in SupportedLocales.All)
        {
            text.SetLocale(locale.Code);
            Assert.False(string.IsNullOrWhiteSpace(text.Get("brand.name")));
        }

        // Smart auto-fallback: key missing in gu.json auto-transliterates from hi.json
        text.SetLocale("gu");
        string guConfirm = text.Get("setup.confirm_pin_label");
        Assert.False(string.IsNullOrWhiteSpace(guConfirm));
        Assert.NotEqual("setup.confirm_pin_label", guConfirm);
    }
}
