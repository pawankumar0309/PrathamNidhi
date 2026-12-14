package com.prathamnidhi.application

import com.prathamnidhi.application.security.PinHashHelper
import com.prathamnidhi.application.usecases.InitDatabaseUseCase
import com.prathamnidhi.application.usecases.OwnerLoginUseCase
import com.prathamnidhi.application.usecases.SaveBillUseCase
import com.prathamnidhi.domain.entities.ActivityLog
import com.prathamnidhi.domain.entities.AppUser
import com.prathamnidhi.domain.entities.Bill
import com.prathamnidhi.domain.entities.BillItem
import com.prathamnidhi.domain.errors.DomainResult
import com.prathamnidhi.domain.errors.ErrorCodes
import com.prathamnidhi.domain.repositories.ActivityLogRepository
import com.prathamnidhi.domain.repositories.AuthRepository
import com.prathamnidhi.domain.repositories.BillRepository
import com.prathamnidhi.domain.repositories.DatabaseInitializer
import org.junit.jupiter.api.Assertions.assertEquals
import org.junit.jupiter.api.Assertions.assertFalse
import org.junit.jupiter.api.Assertions.assertTrue
import org.junit.jupiter.api.Test

class Phase7ATests {
    private class InMemoryAuthRepo : AuthRepository {
        var owner: AppUser? = null
        override fun findActiveOwner(): AppUser? = owner
        override fun saveUser(user: AppUser): Long {
            owner = user.copy(userId = 1L)
            return 1L
        }
        override fun updatePinAttempts(userId: Long, failedAttempts: Int, isLocked: Boolean) {
            owner = owner?.copy(failedPinAttempts = failedAttempts, isLocked = isLocked)
        }
    }

    private class InMemoryLogRepo : ActivityLogRepository {
        val logs = mutableListOf<ActivityLog>()
        override fun append(log: ActivityLog) { logs.add(log) }
    }

    @Test
    fun `pin hash verifies valid pin and rejects wrong pin`() {
        val hash = PinHashHelper.hashPin("1234")
        assertTrue(PinHashHelper.verifyPin("1234", hash))
        assertFalse(PinHashHelper.verifyPin("9999", hash))
    }

    @Test
    fun `owner login locks vault after 5 failed attempts`() {
        val auth = InMemoryAuthRepo()
        val logs = InMemoryLogRepo()
        val init = InitDatabaseUseCase(object : DatabaseInitializer {
            override fun initializeVault(vaultKey: String) {}
        }, auth, logs)
        init.execute("Pratham", "1234", "strong-vault-key")

        val login = OwnerLoginUseCase(auth, logs)
        repeat(4) {
            val res = login.execute("0000")
            assertTrue(res is DomainResult.Failure && res.code == ErrorCodes.PIN_FAILED)
        }
        val fifth = login.execute("0000")
        assertTrue(fifth is DomainResult.Failure && fifth.code == ErrorCodes.VAULT_LOCKED)
    }

    @Test
    fun `save bill rejects negative amount and invalid date`() {
        val logs = InMemoryLogRepo()
        val useCase = SaveBillUseCase(object : BillRepository {
            override fun saveBill(bill: Bill, items: List<BillItem>): Long = 10L
        }, logs)

        val badDate = useCase.execute(Bill(billNumber = "B-1", totalAmount = 100.0, businessDate = "14-12-2026"), emptyList())
        assertEquals(ErrorCodes.CLOCK_TAMPERING, (badDate as DomainResult.Failure).code)

        val negative = useCase.execute(Bill(billNumber = "B-2", totalAmount = -50.0, businessDate = "2026-12-14"), emptyList())
        assertTrue(negative is DomainResult.Failure)

        val valid = useCase.execute(
            Bill(billNumber = "B-3", totalAmount = 100.0, businessDate = "2026-12-14"),
            listOf(BillItem(itemName = "Chai", quantity = 2.0, unitPrice = 50.0))
        )
        assertEquals(10L, (valid as DomainResult.Success).value)
    }
}
