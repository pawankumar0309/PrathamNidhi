package com.prathamnidhi.app.ui

import androidx.compose.foundation.Image
import androidx.compose.foundation.background
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.text.KeyboardOptions
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.res.painterResource
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.input.KeyboardType
import androidx.compose.ui.text.input.PasswordVisualTransformation
import androidx.compose.ui.text.input.VisualTransformation
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.prathamnidhi.app.R
import com.prathamnidhi.app.theme.ThemeTokens

/**
 * Onboarding & Owner PIN login screen with Show/Hide PIN toggle and Confirm PIN.
 */
@Composable
fun AuthScreen(
    onInitializeAndLogin: (ownerName: String, pin: String, confirmPin: String) -> String?
) {
    var ownerName by remember { mutableStateOf("Pratham") }
    var pin by remember { mutableStateOf("") }
    var confirmPin by remember { mutableStateOf("") }
    var showPin by remember { mutableStateOf(false) }
    var statusMessage by remember { mutableStateOf<String?>(null) }

    val visual = if (showPin) VisualTransformation.None else PasswordVisualTransformation()
    val numKeyboard = KeyboardOptions(keyboardType = KeyboardType.NumberPassword)

    Column(
        modifier = Modifier
            .fillMaxSize()
            .background(ThemeTokens.AppBg)
            .padding(24.dp),
        verticalArrangement = Arrangement.Center,
        horizontalAlignment = Alignment.CenterHorizontally
    ) {
        Image(
            painter = painterResource(id = R.drawable.pratham_logo),
            contentDescription = "PrathamNidhi Logo",
            modifier = Modifier.size(84.dp)
        )
        Spacer(modifier = Modifier.height(12.dp))
        Text("PrathamNidhi • प्रथम निधि", fontSize = 22.sp, fontWeight = FontWeight.Bold, color = ThemeTokens.TextPrimary)
        Text("100% Offline • Secure Local Ledger", fontSize = 13.sp, color = ThemeTokens.TextMuted)
        Spacer(modifier = Modifier.height(24.dp))

        Card(
            colors = CardDefaults.cardColors(containerColor = ThemeTokens.Surface),
            shape = RoundedCornerShape(12.dp),
            modifier = Modifier.fillMaxWidth()
        ) {
            Column(modifier = Modifier.padding(16.dp)) {
                OutlinedTextField(
                    value = ownerName,
                    onValueChange = { ownerName = it },
                    label = { Text("Owner Name") },
                    singleLine = true,
                    modifier = Modifier.fillMaxWidth()
                )
                Spacer(modifier = Modifier.height(12.dp))
                OutlinedTextField(
                    value = pin,
                    onValueChange = { if (it.length <= 8) pin = it },
                    label = { Text("PIN (4–8 digits)") },
                    visualTransformation = visual,
                    keyboardOptions = numKeyboard,
                    trailingIcon = {
                        TextButton(onClick = { showPin = !showPin }) {
                            Text(if (showPin) "Hide" else "View", color = ThemeTokens.BrandPrimary)
                        }
                    },
                    singleLine = true,
                    modifier = Modifier.fillMaxWidth()
                )
                Spacer(modifier = Modifier.height(12.dp))
                OutlinedTextField(
                    value = confirmPin,
                    onValueChange = { if (it.length <= 8) confirmPin = it },
                    label = { Text("Confirm PIN") },
                    visualTransformation = visual,
                    keyboardOptions = numKeyboard,
                    singleLine = true,
                    modifier = Modifier.fillMaxWidth()
                )
                Spacer(modifier = Modifier.height(16.dp))
                Button(
                    onClick = { statusMessage = onInitializeAndLogin(ownerName, pin, confirmPin) },
                    colors = ButtonDefaults.buttonColors(containerColor = ThemeTokens.BrandPrimary),
                    modifier = Modifier.fillMaxWidth()
                ) {
                    Text("Get Started →")
                }
                statusMessage?.let { msg ->
                    Spacer(modifier = Modifier.height(10.dp))
                    Text(text = msg, color = ThemeTokens.BrandTilak, fontSize = 13.sp)
                }
            }
        }
    }
}
