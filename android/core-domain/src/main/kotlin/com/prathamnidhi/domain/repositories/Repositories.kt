package com.prathamnidhi.domain.repositories

import com.prathamnidhi.domain.entities.ActivityLog
import com.prathamnidhi.domain.entities.AppUser
import com.prathamnidhi.domain.entities.Bill
import com.prathamnidhi.domain.entities.BillItem

/**
 * Initializes and verifies the encrypted `.hdbx` SQLCipher vault.
 */
interface DatabaseInitializer {
    fun initializeVault(vaultKey: String)
}

/**
 * Manages user lookup, PIN attempt counters, and vault lock state.
 */
interface AuthRepository {
    fun findActiveOwner(): AppUser?
    fun saveUser(user: AppUser): Long
    fun updatePinAttempts(userId: Long, failedAttempts: Int, isLocked: Boolean)
}

/**
 * Persists bills and their line items inside the `.hdbx` vault.
 */
interface BillRepository {
    fun saveBill(bill: Bill, items: List<BillItem>): Long
}

/**
 * Appends immutable audit trail records.
 */
interface ActivityLogRepository {
    fun append(log: ActivityLog)
}
