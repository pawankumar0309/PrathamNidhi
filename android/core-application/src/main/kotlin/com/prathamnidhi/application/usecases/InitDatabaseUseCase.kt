package com.prathamnidhi.application.usecases

import com.prathamnidhi.application.security.PinHashHelper
import com.prathamnidhi.domain.entities.ActivityLog
import com.prathamnidhi.domain.entities.AppUser
import com.prathamnidhi.domain.errors.DomainResult
import com.prathamnidhi.domain.errors.ErrorCodes
import com.prathamnidhi.domain.repositories.ActivityLogRepository
import com.prathamnidhi.domain.repositories.AuthRepository
import com.prathamnidhi.domain.repositories.DatabaseInitializer

/**
 * Initializes the `.hdbx` encrypted vault and creates the initial Owner account if missing.
 */
class InitDatabaseUseCase(
    private val dbInitializer: DatabaseInitializer,
    private val authRepository: AuthRepository,
    private val activityLogRepository: ActivityLogRepository
) {
    fun execute(ownerName: String, pin: String, vaultKey: String): DomainResult<AppUser> {
        if (ownerName.isBlank()) {
            return DomainResult.Failure(ErrorCodes.PIN_FAILED, "Owner name is required.")
        }
        if (!pin.matches(Regex("^\\d{4,8}$"))) {
            return DomainResult.Failure(ErrorCodes.PIN_FAILED, "PIN must be 4 to 8 digits.")
        }
        if (vaultKey.length < 8) {
            return DomainResult.Failure(ErrorCodes.VAULT_LOCKED, "Vault key must be at least 8 characters.")
        }

        dbInitializer.initializeVault(vaultKey)
        val existing = authRepository.findActiveOwner()
        if (existing != null) return DomainResult.Success(existing)

        val owner = AppUser(
            fullName = ownerName.trim(),
            role = "OWNER",
            pinHash = PinHashHelper.hashPin(pin)
        )
        val id = authRepository.saveUser(owner)
        activityLogRepository.append(
            ActivityLog(userId = id, actionCode = "VAULT_INIT", details = "Owner vault initialized")
        )
        return DomainResult.Success(owner.copy(userId = id))
    }
}
