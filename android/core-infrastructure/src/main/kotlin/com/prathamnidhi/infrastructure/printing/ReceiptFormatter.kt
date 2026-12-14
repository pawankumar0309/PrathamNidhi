package com.prathamnidhi.infrastructure.printing

import com.prathamnidhi.domain.entities.Bill
import com.prathamnidhi.domain.entities.BillItem

/**
 * Formats [Bill] receipts for 58mm/80mm ESC/POS thermal printers and A4 HTML/PDF output.
 */
object ReceiptFormatter {
    fun formatThermal(shopName: String, bill: Bill, items: List<BillItem>): String {
        val sb = StringBuilder()
        sb.appendLine(shopName.uppercase())
        sb.appendLine("Bill: ${bill.billNumber} | ${bill.businessDate}")
        sb.appendLine("--------------------------------")
        items.forEach {
            sb.appendLine("${it.itemName} x${it.quantity} = Rs ${it.lineTotal}")
        }
        sb.appendLine("--------------------------------")
        sb.appendLine("TOTAL: Rs ${bill.totalAmount}")
        sb.appendLine("PAID : Rs ${bill.paidAmount}")
        return sb.toString()
    }

    fun formatA4Html(shopName: String, bill: Bill, items: List<BillItem>): String {
        val rows = items.joinToString("") {
            "<tr><td>${it.itemName}</td><td>${it.quantity}</td><td>${it.unitPrice}</td><td>${it.lineTotal}</td></tr>"
        }
        return """
            <html><body>
            <h2>$shopName</h2>
            <p>Bill: ${bill.billNumber} | Date: ${bill.businessDate}</p>
            <table border="1" cellspacing="0" cellpadding="6">
            <tr><th>Item</th><th>Qty</th><th>Rate</th><th>Total</th></tr>$rows
            </table>
            <h3>Total: Rs ${bill.totalAmount}</h3>
            </body></html>
        """.trimIndent()
    }
}
