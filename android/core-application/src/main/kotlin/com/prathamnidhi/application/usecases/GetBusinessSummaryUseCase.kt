package com.prathamnidhi.application.usecases

import com.prathamnidhi.domain.entities.BusinessSummary
import com.prathamnidhi.domain.repositories.SummaryRepository

/**
 * Returns daily cashflow summary while hiding profit/purchase metrics from STAFF users.
 */
class GetBusinessSummaryUseCase(private val summaryRepository: SummaryRepository) {
    fun execute(businessDate: String, userRole: String): BusinessSummary {
        val includeProfit = userRole.equals("OWNER", ignoreCase = true)
        return summaryRepository.getSummary(businessDate, includeProfit)
    }
}
