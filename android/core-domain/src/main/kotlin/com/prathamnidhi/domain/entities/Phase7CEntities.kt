package com.prathamnidhi.domain.entities

/**
 * GIGW 3.0 / WCAG 2.1 AA accessibility preferences (TalkBack, font scale, high contrast).
 */
data class AccessibilitySettings(
    val fontScale: Float = 1.0f, // 0.85f to 1.5f (A- / A+)
    val highContrast: Boolean = false,
    val talkBackHintsEnabled: Boolean = true
)

/**
 * Represents one of the 24 supported Indian & RTL locales.
 */
data class LocaleOption(
    val code: String,
    val displayName: String,
    val isRtl: Boolean = false
)

/**
 * Queued E2EE sync payload awaiting Bluetooth / Wi-Fi Direct / P2P delivery.
 */
data class SyncQueueItem(
    val queueId: Long = 0L,
    val entityType: String,
    val entityId: Long,
    val encryptedPayload: String,
    val status: String = "PENDING",
    val createdAtUtc: String = ""
)
