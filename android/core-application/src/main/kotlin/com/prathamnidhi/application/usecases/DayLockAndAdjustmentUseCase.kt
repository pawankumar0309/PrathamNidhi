package com.prathamnidhi.application.usecases

import com.prathamnidhi.domain.entities.ActivityLog
import com.prathamnidhi.domain.entities.Bill
import com.prathamnidhi.domain.errors.DomainResult
import com.prathamnidhi.domain.errors.ErrorCodes
import com.prathamnidhi.domain.repositories.ActivityLogRepository
import com.prathamnidhi.domain.repositories.BillRepository
import com.prathamnidhi.domain.repositories.DayLockRepository

/**
 * Enforces 11:59 PM day-lock, soft-delete on unlocked bills, and current-date adjustments via `RefBillId`.
 */
class DayLockAndAdjustmentUseCase(
    private val dayLockRepository: DayLockRepository,
    private val billRepository: BillRepository,
    private val activityLogRepository: ActivityLogRepository
) {
    fun lockDay(businessDate: String, lockedAtUtc: String) {
        dayLockRepository.lockDate(businessDate, lockedAtUtc)
        activityLogRepository.append(ActivityLog(actionCode = "DAY_LOCKED", details = "Locked $businessDate"))
    }

    fun softDelete(billId: Long, businessDate: String): DomainResult<Unit> {
        if (dayLockRepository.isDateLocked(businessDate)) {
            return DomainResult.Failure(ErrorCodes.VAULT_LOCKED, "Cannot delete bill on locked date $businessDate.")
        }
        dayLockRepository.softDeleteBill(billId)
        activityLogRepository.append(ActivityLog(actionCode = "BILL_SOFT_DELETED", details = "Bill $billId"))
        return DomainResult.Success(Unit)
    }

    fun recordAdjustment(refBillId: Long, amount: Double, currentDate: String, notes: String): DomainResult<Long> {
        if (dayLockRepository.isDateLocked(currentDate)) {
            return DomainResult.Failure(ErrorCodes.VAULT_LOCKED, "Current date $currentDate is locked.")
        }
        val adjBill = Bill(
            billNumber = "ADJ-$refBillId",
            entryType = "ADJUSTMENT",
            totalAmount = amount,
            businessDate = currentDate,
            refBillId = refBillId,
            notes = notes
        )
        val id = billRepository.saveBill(adjBill, emptyList())
        activityLogRepository.append(ActivityLog(actionCode = "ADJUSTMENT", details = "RefBillId=$refBillId, Amt=$amount"))
        return DomainResult.Success(id)
    }
}
