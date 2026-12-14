package com.prathamnidhi.infrastructure.ipc

import android.net.LocalServerSocket
import java.io.BufferedReader
import java.io.InputStreamReader

/**
 * Zero-port Android LocalSocket IPC server (equivalent to Windows NamedPipeIpcServer).
 */
class LocalSocketIpcServer(private val socketName: String = "PrathamNidhi_IPC") {
    @Volatile
    private var running = false
    private var serverSocket: LocalServerSocket? = null

    fun start(onMessage: (String) -> String) {
        if (running) return
        running = true
        Thread {
            runCatching {
                serverSocket = LocalServerSocket(socketName)
                while (running) {
                    val client = serverSocket?.accept() ?: break
                    client.use {
                        val reader = BufferedReader(InputStreamReader(it.inputStream))
                        val line = reader.readLine() ?: ""
                        val reply = onMessage(line)
                        it.outputStream.write((reply + "\n").toByteArray(Charsets.UTF_8))
                    }
                }
            }
        }.start()
    }

    fun stop() {
        running = false
        runCatching { serverSocket?.close() }
    }
}
