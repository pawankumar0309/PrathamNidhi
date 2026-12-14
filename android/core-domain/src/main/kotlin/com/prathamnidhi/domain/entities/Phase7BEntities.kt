package com.prathamnidhi.domain.entities

/**
 * Represents a shop catalog item with default selling price and purchase rate.
 */
data class CatalogItem(
    val itemId: Long = 0L,
    val itemName: String,
    val defaultPrice: Double = 0.0,
    val purchaseRate: Double = 0.0,
    val isActive: Boolean = true
)

/**
 * Aggregated business cashflow summary with role-based profit visibility.
 */
data class BusinessSummary(
    val totalCashIn: Double,
    val totalUdhaar: Double,
    val totalKharch: Double,
    val estimatedProfit: Double? // Null when hidden for STAFF role
)

/**
 * Preview of a parsed quick-entry text (e.g. "Rahul 500 chai udhaar").
 */
data class ParsedEntryPreview(
    val customerName: String,
    val amount: Double,
    val itemName: String,
    val entryType: String
)
