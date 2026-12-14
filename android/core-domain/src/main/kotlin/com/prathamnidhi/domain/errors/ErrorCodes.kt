package com.prathamnidhi.domain.errors

/**
 * Standard 7 offline error states shared across Windows and Android.
 */
object ErrorCodes {
    const val NO_CONNECTIVITY = "NO_CONNECTIVITY"
    const val SYNC_FAILED = "SYNC_FAILED"
    const val CONFLICT_DETECTED = "CONFLICT_DETECTED"
    const val VAULT_LOCKED = "VAULT_LOCKED"
    const val PIN_FAILED = "PIN_FAILED"
    const val CLOCK_TAMPERING = "CLOCK_TAMPERING"
    const val BACKUP_PENDING = "BACKUP_PENDING"
}

/**
 * Typed domain result wrapper for use cases so UI never crashes on expected business errors.
 */
sealed class DomainResult<out T> {
    data class Success<T>(val value: T) : DomainResult<T>()
    data class Failure(val code: String, val message: String) : DomainResult<Nothing>()
}
