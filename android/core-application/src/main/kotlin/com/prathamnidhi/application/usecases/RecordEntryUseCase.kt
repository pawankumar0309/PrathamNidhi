package com.prathamnidhi.application.usecases

import com.prathamnidhi.domain.entities.ActivityLog
import com.prathamnidhi.domain.entities.Bill
import com.prathamnidhi.domain.errors.DomainResult
import com.prathamnidhi.domain.errors.ErrorCodes
import com.prathamnidhi.domain.repositories.ActivityLogRepository
import com.prathamnidhi.domain.repositories.BillRepository
import com.prathamnidhi.domain.repositories.CustomerRepository
import com.prathamnidhi.domain.repositories.DayLockRepository

/**
 * Records 3-in-1 daily entries (UDHAAR, JAMA, KHARCH) and updates customer balances.
 */
class RecordEntryUseCase(
    private val customerRepository: CustomerRepository,
    private val billRepository: BillRepository,
    private val dayLockRepository: DayLockRepository,
    private val activityLogRepository: ActivityLogRepository
) {
    fun execute(
        customerName: String,
        amount: Double,
        entryType: String,
        businessDate: String,
        notes: String = ""
    ): DomainResult<Long> {
        if (amount <= 0.0) {
            return DomainResult.Failure(ErrorCodes.SYNC_FAILED, "Amount must be greater than zero.")
        }
        if (dayLockRepository.isDateLocked(businessDate)) {
            return DomainResult.Failure(ErrorCodes.VAULT_LOCKED, "Date $businessDate is locked.")
        }

        val customerId = if (entryType != "KHARCH" && customerName.isNotBlank()) {
            val customer = customerRepository.findOrCreateCustomer(customerName.trim())
            val delta = if (entryType == "UDHAAR") amount else -amount
            customerRepository.updateBalance(customer.customerId, delta)
            customer.customerId
        } else null

        val bill = Bill(
            billNumber = "${entryType.take(3)}-${System.currentTimeMillis() % 100000}",
            customerId = customerId,
            entryType = entryType,
            totalAmount = amount,
            paidAmount = if (entryType == "JAMA") amount else 0.0,
            businessDate = businessDate,
            notes = notes
        )
        val id = billRepository.saveBill(bill, emptyList())
        activityLogRepository.append(ActivityLog(actionCode = "ENTRY_$entryType", details = "Amt=$amount"))
        return DomainResult.Success(id)
    }
}
