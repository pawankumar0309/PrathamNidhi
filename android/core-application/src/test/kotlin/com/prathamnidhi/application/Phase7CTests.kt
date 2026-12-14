package com.prathamnidhi.application

import com.prathamnidhi.application.i18n.SupportedLocales
import com.prathamnidhi.application.security.SyncCryptoHelper
import org.junit.jupiter.api.Assertions.assertEquals
import org.junit.jupiter.api.Assertions.assertFalse
import org.junit.jupiter.api.Assertions.assertTrue
import org.junit.jupiter.api.Test

class Phase7CTests {
    @Test
    fun `supported locales includes 24 languages and rtl flags`() {
        assertEquals(24, SupportedLocales.all.size)
        assertTrue(SupportedLocales.isRtl("ur"))
        assertFalse(SupportedLocales.isRtl("hi"))
    }

    @Test
    fun `aes 256 gcm encrypts and decrypts sync payload`() {
        val key = ByteArray(32) { it.toByte() }
        val secret = """{"billNumber":"B-101","totalAmount":500.0}"""
        val encrypted = SyncCryptoHelper.encrypt(secret, key)
        assertEquals(secret, SyncCryptoHelper.decrypt(encrypted, key))
    }
}
