package com.prathamnidhi.application.usecases

import com.prathamnidhi.domain.entities.ParsedEntryPreview

/**
 * Parses quick text/voice input (e.g. "Rahul 500 chai udhaar") into a structured [ParsedEntryPreview].
 */
object ParseQuickEntryUseCase {
    fun parse(input: String): ParsedEntryPreview? {
        val tokens = input.trim().split(Regex("\\s+"))
        if (tokens.size < 2) return null

        val amount = tokens.firstNotNullOfOrNull { it.toDoubleOrNull() } ?: return null
        val lower = input.lowercase()
        val entryType = when {
            lower.contains("jama") -> "JAMA"
            lower.contains("kharch") -> "KHARCH"
            else -> "UDHAAR"
        }
        val customerName = tokens.firstOrNull { it.toDoubleOrNull() == null } ?: "Walk-in"
        val itemName = tokens.filter {
            it.toDoubleOrNull() == null &&
                !it.equals(customerName, ignoreCase = true) &&
                it.lowercase() !in setOf("udhaar", "jama", "kharch")
        }.joinToString(" ").ifBlank { "General" }

        return ParsedEntryPreview(customerName, amount, itemName, entryType)
    }
}
