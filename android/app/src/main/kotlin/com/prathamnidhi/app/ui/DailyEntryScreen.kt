package com.prathamnidhi.app.ui

import androidx.compose.foundation.background
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.prathamnidhi.app.theme.ThemeTokens
import com.prathamnidhi.application.usecases.ParseQuickEntryUseCase

/**
 * 3-in-1 Daily Entry screen (Udhaar / Jama / Kharch + Quick Entry parser) with Owner header.
 */
@Composable
fun DailyEntryScreen(
    ownerName: String,
    onLockVault: () -> Unit,
    onSaveEntry: (customerName: String, amount: Double, entryType: String) -> String
) {
    var quickInput by remember { mutableStateOf("") }
    var customerName by remember { mutableStateOf("") }
    var amountText by remember { mutableStateOf("") }
    var entryType by remember { mutableStateOf("UDHAAR") }
    var status by remember { mutableStateOf<String?>(null) }

    Column(
        modifier = Modifier
            .fillMaxSize()
            .background(ThemeTokens.AppBg)
            .padding(16.dp)
    ) {
        Row(
            modifier = Modifier.fillMaxWidth(),
            horizontalArrangement = Arrangement.SpaceBetween,
            verticalAlignment = Alignment.CenterVertically
        ) {
            Column {
                Text("Daily Entry (3-in-1)", fontSize = 20.sp, fontWeight = FontWeight.Bold, color = ThemeTokens.TextPrimary)
                Text("Welcome, $ownerName", fontSize = 13.sp, color = ThemeTokens.TextMuted)
            }
            OutlinedButton(onClick = onLockVault) { Text("Lock") }
        }
        Spacer(modifier = Modifier.height(12.dp))

        OutlinedTextField(
            value = quickInput,
            onValueChange = {
                quickInput = it
                ParseQuickEntryUseCase.parse(it)?.let { p ->
                    customerName = p.customerName
                    amountText = p.amount.toString()
                    entryType = p.entryType
                }
            },
            label = { Text("Quick Entry (e.g. Rahul 500 chai udhaar)") },
            singleLine = true,
            modifier = Modifier.fillMaxWidth()
        )
        Spacer(modifier = Modifier.height(12.dp))

        Card(colors = CardDefaults.cardColors(containerColor = ThemeTokens.Surface), shape = RoundedCornerShape(12.dp)) {
            Column(modifier = Modifier.padding(16.dp)) {
                OutlinedTextField(
                    value = customerName,
                    onValueChange = { customerName = it },
                    label = { Text("Customer / Party") },
                    singleLine = true,
                    modifier = Modifier.fillMaxWidth()
                )
                Spacer(modifier = Modifier.height(8.dp))
                OutlinedTextField(
                    value = amountText,
                    onValueChange = { amountText = it },
                    label = { Text("Amount (Rs)") },
                    singleLine = true,
                    modifier = Modifier.fillMaxWidth()
                )
                Spacer(modifier = Modifier.height(8.dp))
                Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                    listOf("UDHAAR", "JAMA", "KHARCH").forEach { type ->
                        FilterChip(
                            selected = entryType == type,
                            onClick = { entryType = type },
                            label = { Text(type) }
                        )
                    }
                }
                Spacer(modifier = Modifier.height(12.dp))
                Button(
                    onClick = {
                        val amt = amountText.toDoubleOrNull() ?: 0.0
                        status = onSaveEntry(customerName, amt, entryType)
                    },
                    colors = ButtonDefaults.buttonColors(containerColor = ThemeTokens.BrandPrimary),
                    modifier = Modifier.fillMaxWidth()
                ) {
                    Text("Save Entry")
                }
                status?.let {
                    Spacer(modifier = Modifier.height(8.dp))
                    Text(it, color = ThemeTokens.SuccessDark, fontSize = 13.sp)
                }
            }
        }
    }
}
