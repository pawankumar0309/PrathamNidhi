package com.prathamnidhi.application.usecases

import com.prathamnidhi.application.security.PinHashHelper
import com.prathamnidhi.domain.entities.ActivityLog
import com.prathamnidhi.domain.entities.AppUser
import com.prathamnidhi.domain.errors.DomainResult
import com.prathamnidhi.domain.errors.ErrorCodes
import com.prathamnidhi.domain.repositories.ActivityLogRepository
import com.prathamnidhi.domain.repositories.AuthRepository

/**
 * Authenticates the shop Owner using a 4–8 digit PIN and enforces 5-try lockout.
 */
class OwnerLoginUseCase(
    private val authRepository: AuthRepository,
    private val activityLogRepository: ActivityLogRepository
) {
    companion object {
        const val MAX_ATTEMPTS = 5
    }

    fun execute(pin: String): DomainResult<AppUser> {
        val owner = authRepository.findActiveOwner()
            ?: return DomainResult.Failure(ErrorCodes.VAULT_LOCKED, "No active owner found.")

        if (owner.isLocked) {
            return DomainResult.Failure(ErrorCodes.VAULT_LOCKED, "Vault locked after 5 failed attempts.")
        }

        if (PinHashHelper.verifyPin(pin, owner.pinHash)) {
            if (owner.failedPinAttempts > 0) {
                authRepository.updatePinAttempts(owner.userId, failedAttempts = 0, isLocked = false)
            }
            activityLogRepository.append(
                ActivityLog(userId = owner.userId, actionCode = "LOGIN_SUCCESS", details = "Owner logged in")
            )
            return DomainResult.Success(owner.copy(failedPinAttempts = 0))
        }

        val nextAttempts = owner.failedPinAttempts + 1
        val lockNow = nextAttempts >= MAX_ATTEMPTS
        authRepository.updatePinAttempts(owner.userId, nextAttempts, lockNow)
        activityLogRepository.append(
            ActivityLog(
                userId = owner.userId,
                actionCode = if (lockNow) ErrorCodes.VAULT_LOCKED else ErrorCodes.PIN_FAILED,
                details = "Failed PIN attempt $nextAttempts/$MAX_ATTEMPTS"
            )
        )
        return if (lockNow) {
            DomainResult.Failure(ErrorCodes.VAULT_LOCKED, "Vault locked after 5 failed attempts.")
        } else {
            DomainResult.Failure(ErrorCodes.PIN_FAILED, "Invalid PIN. Attempt $nextAttempts of $MAX_ATTEMPTS.")
        }
    }
}
