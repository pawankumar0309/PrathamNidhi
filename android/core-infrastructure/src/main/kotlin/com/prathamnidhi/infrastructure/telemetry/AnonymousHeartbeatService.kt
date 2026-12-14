package com.prathamnidhi.infrastructure.telemetry

/**
 * BR-35: Anonymous install/online heartbeat (0 KB shop data, skips silently when offline).
 */
data class HeartbeatPayload(
    val appVersion: String = "1.0.0-7D",
    val platform: String = "ANDROID",
    val activeNoticeId: String? = null
)

object AnonymousHeartbeatService {
    /**
     * Builds an anonymous heartbeat payload containing zero shop, customer, or financial data.
     */
    fun buildPayload(appVersion: String = "1.0.0-7D"): HeartbeatPayload =
        HeartbeatPayload(appVersion = appVersion, platform = "ANDROID")
}
