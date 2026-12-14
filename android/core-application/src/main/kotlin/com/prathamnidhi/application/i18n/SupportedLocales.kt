package com.prathamnidhi.application.i18n

import com.prathamnidhi.domain.entities.LocaleOption

/**
 * Registry of all 24 supported languages (22 8th-Schedule + English + Marwari) with RTL flags.
 */
object SupportedLocales {
    val all: List<LocaleOption> = listOf(
        LocaleOption("en", "English"),
        LocaleOption("hi", "हिन्दी"),
        LocaleOption("mwr", "मारवाड़ी"),
        LocaleOption("ur", "اردو", isRtl = true),
        LocaleOption("ks", "कॉशुर / کٲشُر", isRtl = true),
        LocaleOption("sd", "سنڌي", isRtl = true),
        LocaleOption("as", "অসমীয়া"),
        LocaleOption("bn", "বাংলা"),
        LocaleOption("brx", "बड़ो"),
        LocaleOption("doi", "डोगरी"),
        LocaleOption("gu", "ગુજરાતી"),
        LocaleOption("kn", "ಕನ್ನಡ"),
        LocaleOption("kok", "कोंकणी"),
        LocaleOption("mai", "मैथिली"),
        LocaleOption("ml", "മലയാളം"),
        LocaleOption("mni", "মৈতৈলোন্"),
        LocaleOption("mr", "मराठी"),
        LocaleOption("ne", "नेपाली"),
        LocaleOption("or", "ଓଡ଼ିଆ"),
        LocaleOption("pa", "ਪੰਜਾਬੀ"),
        LocaleOption("sa", "संस्कृतम्"),
        LocaleOption("sat", "ᱥᱟᱱᱛᱟᱲᱤ"),
        LocaleOption("ta", "தமிழ்"),
        LocaleOption("te", "తెలుగు")
    )

    fun isRtl(code: String): Boolean = all.firstOrNull { it.code == code }?.isRtl == true
}
