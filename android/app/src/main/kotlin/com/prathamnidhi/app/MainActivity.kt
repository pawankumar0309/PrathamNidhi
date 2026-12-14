package com.prathamnidhi.app

import android.os.Bundle
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import com.prathamnidhi.app.theme.PrathamNidhiTheme
import com.prathamnidhi.app.ui.AuthScreen
import com.prathamnidhi.application.usecases.InitDatabaseUseCase
import com.prathamnidhi.application.usecases.OwnerLoginUseCase
import com.prathamnidhi.domain.errors.DomainResult
import com.prathamnidhi.infrastructure.db.AppDbContext

/**
 * Main entry point for PrathamNidhi Android app (Phase 7A).
 */
class MainActivity : ComponentActivity() {
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        val dbContext = AppDbContext(applicationContext)
        val initUseCase = InitDatabaseUseCase(dbContext, dbContext, dbContext)
        val loginUseCase = OwnerLoginUseCase(dbContext, dbContext)

        setContent {
            PrathamNidhiTheme {
                AuthScreen { ownerName, pin ->
                    val initResult = initUseCase.execute(ownerName, pin, "prathamnidhi-local-vault-key")
                    if (initResult is DomainResult.Failure) {
                        return@AuthScreen "${initResult.code}: ${initResult.message}"
                    }
                    when (val loginResult = loginUseCase.execute(pin)) {
                        is DomainResult.Success -> "Welcome, ${loginResult.value.fullName}! Vault unlocked."
                        is DomainResult.Failure -> "${loginResult.code}: ${loginResult.message}"
                    }
                }
            }
        }
    }
}
