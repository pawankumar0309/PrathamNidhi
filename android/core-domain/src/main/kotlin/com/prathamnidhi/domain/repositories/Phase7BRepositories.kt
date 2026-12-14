package com.prathamnidhi.domain.repositories

import com.prathamnidhi.domain.entities.BusinessSummary
import com.prathamnidhi.domain.entities.Customer

/**
 * Manages customer lookup and Udhaar/Jama balance updates.
 */
interface CustomerRepository {
    fun findOrCreateCustomer(fullName: String): Customer
    fun updateBalance(customerId: Long, delta: Double)
}

/**
 * Enforces 11:59 PM auto day-lock and soft-delete/adjustment rules.
 */
interface DayLockRepository {
    fun isDateLocked(businessDate: String): Boolean
    fun lockDate(businessDate: String, lockedAtUtc: String)
    fun softDeleteBill(billId: Long)
}

/**
 * Queries aggregated cashflow and profit metrics for a business date.
 */
interface SummaryRepository {
    fun getSummary(businessDate: String, includeProfit: Boolean): BusinessSummary
}
