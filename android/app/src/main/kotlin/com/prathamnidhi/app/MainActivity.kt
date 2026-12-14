package com.prathamnidhi.app

import android.os.Bundle
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.compose.runtime.*
import com.prathamnidhi.app.theme.PrathamNidhiTheme
import com.prathamnidhi.app.ui.AuthScreen
import com.prathamnidhi.app.ui.DailyEntryScreen
import com.prathamnidhi.application.usecases.InitDatabaseUseCase
import com.prathamnidhi.application.usecases.OwnerLoginUseCase
import com.prathamnidhi.application.usecases.RecordEntryUseCase
import com.prathamnidhi.domain.entities.AppUser
import com.prathamnidhi.domain.errors.DomainResult
import com.prathamnidhi.infrastructure.db.AppDbContext
import java.text.SimpleDateFormat
import java.util.Date
import java.util.Locale

/**
 * Main entry point for PrathamNidhi Android app — routes between AuthScreen and DailyEntryScreen.
 */
class MainActivity : ComponentActivity() {
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        val dbContext = AppDbContext(applicationContext)
        val initUseCase = InitDatabaseUseCase(dbContext, dbContext, dbContext)
        val loginUseCase = OwnerLoginUseCase(dbContext, dbContext)

        setContent {
            PrathamNidhiTheme {
                var currentUser by remember { mutableStateOf<AppUser?>(null) }

                if (currentUser == null) {
                    AuthScreen { ownerName, pin, confirmPin ->
                        if (pin != confirmPin) return@AuthScreen "PIN and Confirm PIN do not match."
                        val initResult = initUseCase.execute(ownerName, pin, "prathamnidhi-local-vault-key")
                        if (initResult is DomainResult.Failure) {
                            return@AuthScreen "${initResult.code}: ${initResult.message}"
                        }
                        when (val loginResult = loginUseCase.execute(pin)) {
                            is DomainResult.Success -> {
                                currentUser = loginResult.value
                                null
                            }
                            is DomainResult.Failure -> "${loginResult.code}: ${loginResult.message}"
                        }
                    }
                } else {
                    val today = SimpleDateFormat("yyyy-MM-dd", Locale.US).format(Date())
                    val phase7BAdapter = remember { dbContext.createPhase7BAdapter() }
                    val recordUseCase = remember {
                        RecordEntryUseCase(phase7BAdapter, dbContext, phase7BAdapter, dbContext)
                    }
                    DailyEntryScreen(
                        ownerName = currentUser?.fullName ?: "Owner",
                        onLockVault = { currentUser = null },
                        onSaveEntry = { customerName, amount, entryType ->
                            when (val res = recordUseCase.execute(customerName, amount, entryType, today)) {
                                is DomainResult.Success -> "Saved #$entryType (ID: ${res.value})"
                                is DomainResult.Failure -> "${res.code}: ${res.message}"
                            }
                        }
                    )
                }
            }
        }
    }
}
