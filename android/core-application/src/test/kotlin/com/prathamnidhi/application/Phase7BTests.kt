package com.prathamnidhi.application

import com.prathamnidhi.application.usecases.ClockTamperingGuard
import com.prathamnidhi.application.usecases.GetBusinessSummaryUseCase
import com.prathamnidhi.application.usecases.ParseQuickEntryUseCase
import com.prathamnidhi.domain.entities.BusinessSummary
import com.prathamnidhi.domain.errors.DomainResult
import com.prathamnidhi.domain.errors.ErrorCodes
import com.prathamnidhi.domain.repositories.SummaryRepository
import org.junit.jupiter.api.Assertions.assertEquals
import org.junit.jupiter.api.Assertions.assertNull
import org.junit.jupiter.api.Assertions.assertTrue
import org.junit.jupiter.api.Test

class Phase7BTests {
    @Test
    fun `clock tampering guard rejects back-dated clock`() {
        val res = ClockTamperingGuard.validateDate("2026-12-13", "2026-12-14")
        assertTrue(res is DomainResult.Failure && res.code == ErrorCodes.CLOCK_TAMPERING)
    }

    @Test
    fun `parse quick entry extracts customer amount item and type`() {
        val parsed = ParseQuickEntryUseCase.parse("Rahul 500 chai udhaar")
        assertEquals("Rahul", parsed?.customerName)
        assertEquals(500.0, parsed?.amount)
        assertEquals("chai", parsed?.itemName)
        assertEquals("UDHAAR", parsed?.entryType)
    }

    @Test
    fun `business summary hides profit for staff role`() {
        val repo = object : SummaryRepository {
            override fun getSummary(businessDate: String, includeProfit: Boolean): BusinessSummary =
                BusinessSummary(1000.0, 200.0, 100.0, if (includeProfit) 300.0 else null)
        }
        val useCase = GetBusinessSummaryUseCase(repo)
        assertEquals(300.0, useCase.execute("2026-12-14", "OWNER").estimatedProfit)
        assertNull(useCase.execute("2026-12-14", "STAFF").estimatedProfit)
    }
}
