package com.prathamnidhi.infrastructure.db

import android.content.ContentValues
import android.content.Context
import com.prathamnidhi.domain.entities.ActivityLog
import com.prathamnidhi.domain.entities.AppUser
import com.prathamnidhi.domain.entities.Bill
import com.prathamnidhi.domain.entities.BillItem
import com.prathamnidhi.domain.repositories.ActivityLogRepository
import com.prathamnidhi.domain.repositories.AuthRepository
import com.prathamnidhi.domain.repositories.BillRepository
import com.prathamnidhi.domain.repositories.DatabaseInitializer
import net.zetetic.database.sqlcipher.SQLiteDatabase
import java.io.File

/**
 * Manages the encrypted `.hdbx` SQLCipher database and implements Phase 7A repositories.
 */
class AppDbContext(
    private val context: Context,
    private val dbFileName: String = "prathamnidhi.hdbx"
) : DatabaseInitializer, AuthRepository, BillRepository, ActivityLogRepository {

    companion object {
        init {
            System.loadLibrary("sqlcipher")
        }
    }

    private var db: SQLiteDatabase? = null

    /**
     * Opens or creates the `.hdbx` vault using [vaultKey] and applies the 10-table schema.
     */
    override fun initializeVault(vaultKey: String) {
        if (db?.isOpen == true) return
        val dbFile = File(context.filesDir, dbFileName)
        val opened = SQLiteDatabase.openOrCreateDatabase(dbFile, vaultKey, null, null)
        SchemaSql.statements.forEach { opened.execSQL(it) }
        db = opened
    }

    private fun requireDb(): SQLiteDatabase =
        db ?: error("Vault is not initialized. Call initializeVault first.")

    /**
     * Creates a [Phase7BRepositoryAdapter] backed by this initialized SQLCipher database.
     */
    fun createPhase7BAdapter(): Phase7BRepositoryAdapter =
        Phase7BRepositoryAdapter { requireDb() }

    override fun findActiveOwner(): AppUser? {
        val cursor = requireDb().rawQuery(
            "SELECT UserId, FullName, Role, PinHash, FailedPinAttempts, IsLocked, IsActive, CreatedAtUtc " +
                "FROM AppUsers WHERE Role = 'OWNER' AND IsActive = 1 LIMIT 1",
            null
        )
        return cursor.use {
            if (!it.moveToFirst()) null
            else AppUser(
                userId = it.getLong(0),
                fullName = it.getString(1),
                role = it.getString(2),
                pinHash = it.getString(3),
                failedPinAttempts = it.getInt(4),
                isLocked = it.getInt(5) == 1,
                isActive = it.getInt(6) == 1,
                createdAtUtc = it.getString(7) ?: ""
            )
        }
    }

    override fun saveUser(user: AppUser): Long {
        val values = ContentValues().apply {
            put("FullName", user.fullName)
            put("Role", user.role)
            put("PinHash", user.pinHash)
            put("FailedPinAttempts", user.failedPinAttempts)
            put("IsLocked", if (user.isLocked) 1 else 0)
            put("IsActive", if (user.isActive) 1 else 0)
        }
        return requireDb().insert("AppUsers", null, values)
    }

    override fun updatePinAttempts(userId: Long, failedAttempts: Int, isLocked: Boolean) {
        val values = ContentValues().apply {
            put("FailedPinAttempts", failedAttempts)
            put("IsLocked", if (isLocked) 1 else 0)
        }
        requireDb().update("AppUsers", values, "UserId = ?", arrayOf(userId.toString()))
    }

    override fun saveBill(bill: Bill, items: List<BillItem>): Long {
        val database = requireDb()
        database.beginTransaction()
        return try {
            val billValues = ContentValues().apply {
                put("BillNumber", bill.billNumber)
                put("CustomerId", bill.customerId)
                put("EntryType", bill.entryType)
                put("TotalAmount", bill.totalAmount)
                put("PaidAmount", bill.paidAmount)
                put("BusinessDate", bill.businessDate)
                put("RefBillId", bill.refBillId)
                put("Notes", bill.notes)
                put("IsLocked", if (bill.isLocked) 1 else 0)
                put("IsActive", if (bill.isActive) 1 else 0)
                put("CreatedByUserId", bill.createdByUserId)
            }
            val billId = database.insert("Bills", null, billValues)
            items.forEach { item ->
                val itemValues = ContentValues().apply {
                    put("BillId", billId)
                    put("ItemName", item.itemName)
                    put("Quantity", item.quantity)
                    put("UnitPrice", item.unitPrice)
                    put("PurchaseRate", item.purchaseRate)
                    put("LineTotal", item.lineTotal)
                }
                database.insert("BillItems", null, itemValues)
            }
            database.setTransactionSuccessful()
            billId
        } finally {
            database.endTransaction()
        }
    }

    override fun append(log: ActivityLog) {
        val values = ContentValues().apply {
            put("UserId", log.userId)
            put("ActionCode", log.actionCode)
            put("Details", log.details)
        }
        requireDb().insert("ActivityLogs", null, values)
    }
}
