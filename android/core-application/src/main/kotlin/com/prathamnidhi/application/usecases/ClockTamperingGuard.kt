package com.prathamnidhi.application.usecases

import com.prathamnidhi.domain.errors.DomainResult
import com.prathamnidhi.domain.errors.ErrorCodes

/**
 * Detects back-dating or device clock tampering by comparing [currentDate] against [lastRecordedDate].
 */
object ClockTamperingGuard {
    fun validateDate(currentDate: String, lastRecordedDate: String?): DomainResult<Unit> {
        if (!currentDate.matches(Regex("^\\d{4}-\\d{2}-\\d{2}$"))) {
            return DomainResult.Failure(ErrorCodes.CLOCK_TAMPERING, "Invalid date format.")
        }
        if (lastRecordedDate != null && currentDate < lastRecordedDate) {
            return DomainResult.Failure(
                ErrorCodes.CLOCK_TAMPERING,
                "Device clock ($currentDate) is behind last recorded date ($lastRecordedDate)."
            )
        }
        return DomainResult.Success(Unit)
    }
}
