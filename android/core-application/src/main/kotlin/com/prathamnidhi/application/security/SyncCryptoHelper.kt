package com.prathamnidhi.application.security

import java.security.SecureRandom
import java.util.Base64
import javax.crypto.Cipher
import javax.crypto.spec.GCMParameterSpec
import javax.crypto.spec.SecretKeySpec

/**
 * AES-256-GCM helper for end-to-end encrypted (E2EE) P2P sync payloads.
 */
object SyncCryptoHelper {
    private const val GCM_TAG_BITS = 128
    private const val IV_BYTES = 12
    private val random = SecureRandom()

    fun encrypt(plainText: String, key32Bytes: ByteArray): String {
        require(key32Bytes.size == 32) { "AES-256 key must be 32 bytes." }
        val iv = ByteArray(IV_BYTES).also { random.nextBytes(it) }
        val cipher = Cipher.getInstance("AES/GCM/NoPadding")
        cipher.init(Cipher.ENCRYPT_MODE, SecretKeySpec(key32Bytes, "AES"), GCMParameterSpec(GCM_TAG_BITS, iv))
        val encrypted = cipher.doFinal(plainText.toByteArray(Charsets.UTF_8))
        val enc = Base64.getEncoder()
        return "${enc.encodeToString(iv)}:${enc.encodeToString(encrypted)}"
    }

    fun decrypt(payload: String, key32Bytes: ByteArray): String {
        require(key32Bytes.size == 32) { "AES-256 key must be 32 bytes." }
        val parts = payload.split(":")
        require(parts.size == 2) { "Invalid encrypted payload format." }
        val dec = Base64.getDecoder()
        val iv = dec.decode(parts[0])
        val cipherBytes = dec.decode(parts[1])
        val cipher = Cipher.getInstance("AES/GCM/NoPadding")
        cipher.init(Cipher.DECRYPT_MODE, SecretKeySpec(key32Bytes, "AES"), GCMParameterSpec(GCM_TAG_BITS, iv))
        return String(cipher.doFinal(cipherBytes), Charsets.UTF_8)
    }
}
