package com.prathamnidhi.application.security

import java.security.MessageDigest
import java.security.SecureRandom
import java.util.Base64

/**
 * Generates and verifies salted SHA-256 PIN hashes for offline owner/staff authentication.
 */
object PinHashHelper {
    private val random = SecureRandom()

    /**
     * Validates that [pin] is 4 to 8 numeric digits and returns a `salt:hash` string.
     */
    fun hashPin(pin: String): String {
        require(pin.matches(Regex("^\\d{4,8}$"))) { "PIN must be 4 to 8 digits." }
        val salt = ByteArray(16).also { random.nextBytes(it) }
        val digest = sha256(salt + pin.toByteArray(Charsets.UTF_8))
        val enc = Base64.getEncoder()
        return "${enc.encodeToString(salt)}:${enc.encodeToString(digest)}"
    }

    /**
     * Verifies a candidate [pin] against a stored `salt:hash` string in constant time.
     */
    fun verifyPin(pin: String, storedHash: String): Boolean {
        val parts = storedHash.split(":")
        if (parts.size != 2) return false
        val dec = Base64.getDecoder()
        val salt = runCatching { dec.decode(parts[0]) }.getOrNull() ?: return false
        val expected = runCatching { dec.decode(parts[1]) }.getOrNull() ?: return false
        val actual = sha256(salt + pin.toByteArray(Charsets.UTF_8))
        return MessageDigest.isEqual(expected, actual)
    }

    private fun sha256(bytes: ByteArray): ByteArray =
        MessageDigest.getInstance("SHA-256").digest(bytes)
}
