package com.prathamnidhi.domain.entities

/**
 * Represents a shop user (Owner or Staff) stored in the `.hdbx` vault.
 * Used for PIN authentication, lockout tracking, and role-based access control.
 */
data class AppUser(
    val userId: Long = 0L,
    val fullName: String,
    val role: String = "OWNER", // "OWNER" or "STAFF"
    val pinHash: String = "",
    val failedPinAttempts: Int = 0,
    val isLocked: Boolean = false,
    val isActive: Boolean = true,
    val createdAtUtc: String = ""
)

/**
 * Represents a shop customer or supplier for Udhaar/Jama tracking.
 */
data class Customer(
    val customerId: Long = 0L,
    val fullName: String,
    val phoneNumber: String = "",
    val currentBalance: Double = 0.0,
    val isActive: Boolean = true,
    val updatedAtUtc: String = ""
)

/**
 * Represents a billing, udhaar, jama, kharch, or adjustment transaction.
 */
data class Bill(
    val billId: Long = 0L,
    val billNumber: String,
    val customerId: Long? = null,
    val entryType: String = "CASH_SALE", // CASH_SALE, UDHAAR, JAMA, KHARCH, ADJUSTMENT
    val totalAmount: Double,
    val paidAmount: Double = 0.0,
    val businessDate: String, // yyyy-MM-dd
    val refBillId: Long? = null,
    val notes: String = "",
    val isLocked: Boolean = false,
    val isActive: Boolean = true,
    val createdByUserId: Long = 1L,
    val createdAtUtc: String = ""
)

/**
 * Represents a single line item inside a [Bill].
 */
data class BillItem(
    val billItemId: Long = 0L,
    val billId: Long = 0L,
    val itemName: String,
    val quantity: Double,
    val unitPrice: Double,
    val purchaseRate: Double = 0.0,
    val lineTotal: Double = quantity * unitPrice
)

/**
 * Append-only audit log entry for security-sensitive and business actions.
 */
data class ActivityLog(
    val logId: Long = 0L,
    val userId: Long? = null,
    val actionCode: String,
    val details: String,
    val createdAtUtc: String = ""
)
