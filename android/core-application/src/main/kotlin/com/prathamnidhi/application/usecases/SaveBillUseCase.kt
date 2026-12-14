package com.prathamnidhi.application.usecases

import com.prathamnidhi.domain.entities.ActivityLog
import com.prathamnidhi.domain.entities.Bill
import com.prathamnidhi.domain.entities.BillItem
import com.prathamnidhi.domain.errors.DomainResult
import com.prathamnidhi.domain.errors.ErrorCodes
import com.prathamnidhi.domain.repositories.ActivityLogRepository
import com.prathamnidhi.domain.repositories.BillRepository

/**
 * Validates and persists a [Bill] with its [BillItem]s into the `.hdbx` vault.
 */
class SaveBillUseCase(
    private val billRepository: BillRepository,
    private val activityLogRepository: ActivityLogRepository
) {
    private val dateRegex = Regex("^\\d{4}-\\d{2}-\\d{2}$")

    fun execute(bill: Bill, items: List<BillItem>): DomainResult<Long> {
        if (bill.billNumber.isBlank()) {
            return DomainResult.Failure(ErrorCodes.SYNC_FAILED, "Bill number is required.")
        }
        if (!bill.businessDate.matches(dateRegex)) {
            return DomainResult.Failure(ErrorCodes.CLOCK_TAMPERING, "Business date must be yyyy-MM-dd.")
        }
        if (bill.totalAmount < 0.0 || bill.paidAmount < 0.0) {
            return DomainResult.Failure(ErrorCodes.SYNC_FAILED, "Amounts cannot be negative.")
        }
        if (items.any { it.itemName.isBlank() || it.quantity <= 0.0 || it.unitPrice < 0.0 }) {
            return DomainResult.Failure(ErrorCodes.SYNC_FAILED, "Each item needs a name, positive quantity, and non-negative price.")
        }

        val id = billRepository.saveBill(bill, items)
        activityLogRepository.append(
            ActivityLog(
                userId = bill.createdByUserId,
                actionCode = "BILL_SAVED",
                details = "Saved bill ${bill.billNumber} (${bill.totalAmount})"
            )
        )
        return DomainResult.Success(id)
    }
}
