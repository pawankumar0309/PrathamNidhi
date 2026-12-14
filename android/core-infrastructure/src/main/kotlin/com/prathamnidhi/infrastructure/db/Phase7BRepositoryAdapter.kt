package com.prathamnidhi.infrastructure.db

import android.content.ContentValues
import com.prathamnidhi.domain.entities.BusinessSummary
import com.prathamnidhi.domain.entities.Customer
import com.prathamnidhi.domain.repositories.CustomerRepository
import com.prathamnidhi.domain.repositories.DayLockRepository
import com.prathamnidhi.domain.repositories.SummaryRepository
import net.zetetic.database.sqlcipher.SQLiteDatabase

/**
 * Implements Phase 7B [CustomerRepository], [DayLockRepository], and [SummaryRepository] over SQLCipher.
 */
class Phase7BRepositoryAdapter(private val dbProvider: () -> SQLiteDatabase) :
    CustomerRepository, DayLockRepository, SummaryRepository {

    override fun findOrCreateCustomer(fullName: String): Customer {
        val db = dbProvider()
        val cursor = db.rawQuery(
            "SELECT CustomerId, FullName, PhoneNumber, CurrentBalance FROM Customers WHERE FullName = ? LIMIT 1",
            arrayOf(fullName)
        )
        cursor.use {
            if (it.moveToFirst()) {
                return Customer(it.getLong(0), it.getString(1), it.getString(2), it.getDouble(3))
            }
        }
        val values = ContentValues().apply { put("FullName", fullName) }
        val id = db.insert("Customers", null, values)
        return Customer(customerId = id, fullName = fullName)
    }

    override fun updateBalance(customerId: Long, delta: Double) {
        dbProvider().execSQL(
            "UPDATE Customers SET CurrentBalance = CurrentBalance + ? WHERE CustomerId = ?",
            arrayOf(delta, customerId)
        )
    }

    override fun isDateLocked(businessDate: String): Boolean {
        val cursor = dbProvider().rawQuery(
            "SELECT IsLocked FROM DayLocks WHERE BusinessDate = ? LIMIT 1",
            arrayOf(businessDate)
        )
        return cursor.use { it.moveToFirst() && it.getInt(0) == 1 }
    }

    override fun lockDate(businessDate: String, lockedAtUtc: String) {
        dbProvider().execSQL(
            "INSERT OR REPLACE INTO DayLocks (BusinessDate, IsLocked, LockedAtUtc) VALUES (?, 1, ?)",
            arrayOf(businessDate, lockedAtUtc)
        )
    }

    override fun softDeleteBill(billId: Long) {
        val values = ContentValues().apply { put("IsActive", 0) }
        dbProvider().update("Bills", values, "BillId = ?", arrayOf(billId.toString()))
    }

    override fun getSummary(businessDate: String, includeProfit: Boolean): BusinessSummary {
        val db = dbProvider()
        fun sumType(type: String): Double {
            val c = db.rawQuery(
                "SELECT COALESCE(SUM(TotalAmount), 0) FROM Bills WHERE BusinessDate = ? AND EntryType = ? AND IsActive = 1",
                arrayOf(businessDate, type)
            )
            return c.use { if (it.moveToFirst()) it.getDouble(0) else 0.0 }
        }
        val cashIn = sumType("CASH_SALE") + sumType("JAMA")
        val udhaar = sumType("UDHAAR")
        val kharch = sumType("KHARCH")
        val profit = if (includeProfit) (cashIn - kharch) else null
        return BusinessSummary(cashIn, udhaar, kharch, profit)
    }
}
