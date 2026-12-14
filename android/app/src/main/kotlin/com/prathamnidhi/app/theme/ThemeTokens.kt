package com.prathamnidhi.app.theme

import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.lightColorScheme
import androidx.compose.runtime.Composable
import androidx.compose.ui.graphics.Color

/**
 * Pratham Auspicious Saffron Palette — exact match to Windows `ThemeTokens.xaml`.
 */
object ThemeTokens {
    val BrandPrimary = Color(0xFFFF6B00)
    val BrandPrimaryDark = Color(0xFFE65100)
    val BrandPrimaryLight = Color(0xFFFFF3E0)
    val BrandPrimarySubtle = Color(0xFFFFF8F0)
    val BrandPrimaryBorder = Color(0xFFFFCC80)
    val BrandGold = Color(0xFFFFB300)
    val BrandTilak = Color(0xFFD32F2F)

    val SuccessDark = Color(0xFF2E7D32)
    val SuccessLight = Color(0xFFE8F5E9)
    val DangerDark = Color(0xFFEF4444)
    val DangerLight = Color(0xFFFEF2E2)

    val AppBg = Color(0xFFF8FAFC)
    val Surface = Color(0xFFFFFFFF)
    val TextPrimary = Color(0xFF0F172A)
    val TextSecondary = Color(0xFF334155)
    val TextMuted = Color(0xFF64748B)
    val BorderLight = Color(0xFFE2E8F0)
}

private val PrathamColorScheme = lightColorScheme(
    primary = ThemeTokens.BrandPrimary,
    onPrimary = Color.White,
    primaryContainer = ThemeTokens.BrandPrimaryLight,
    onPrimaryContainer = ThemeTokens.BrandPrimaryDark,
    secondary = ThemeTokens.BrandGold,
    background = ThemeTokens.AppBg,
    onBackground = ThemeTokens.TextPrimary,
    surface = ThemeTokens.Surface,
    onSurface = ThemeTokens.TextPrimary,
    error = ThemeTokens.DangerDark
)

@Composable
fun PrathamNidhiTheme(content: @Composable () -> Unit) {
    MaterialTheme(colorScheme = PrathamColorScheme, content = content)
}
