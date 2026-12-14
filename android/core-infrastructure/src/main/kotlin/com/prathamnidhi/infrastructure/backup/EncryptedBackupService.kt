package com.prathamnidhi.infrastructure.backup

import android.content.Context
import java.io.File

/**
 * Exports and restores encrypted `.hdbx.bak` snapshots for offline shop recovery.
 */
class EncryptedBackupService(private val context: Context) {
    fun exportBackup(dbFileName: String = "prathamnidhi.hdbx"): File {
        val source = File(context.filesDir, dbFileName)
        require(source.exists()) { "Vault file not found." }
        val backup = File(context.filesDir, "$dbFileName.bak")
        source.copyTo(backup, overwrite = true)
        return backup
    }

    fun restoreBackup(dbFileName: String = "prathamnidhi.hdbx"): Boolean {
        val backup = File(context.filesDir, "$dbFileName.bak")
        if (!backup.exists()) return false
        val target = File(context.filesDir, dbFileName)
        backup.copyTo(target, overwrite = true)
        return true
    }
}
