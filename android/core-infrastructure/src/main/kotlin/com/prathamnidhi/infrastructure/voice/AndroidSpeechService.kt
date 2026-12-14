package com.prathamnidhi.infrastructure.voice

import android.content.Context
import android.speech.tts.TextToSpeech
import java.util.Locale

/**
 * Zero-dependency offline Android Text-to-Speech service for bill & entry confirmation.
 */
class AndroidSpeechService(context: Context) : TextToSpeech.OnInitListener {
    private var tts: TextToSpeech? = TextToSpeech(context.applicationContext, this)
    private var isReady = false

    override fun onInit(status: Int) {
        isReady = status == TextToSpeech.SUCCESS
        if (isReady) {
            tts?.language = Locale("hi", "IN")
        }
    }

    fun speak(text: String) {
        if (isReady && text.isNotBlank()) {
            tts?.speak(text, TextToSpeech.QUEUE_FLUSH, null, "pratham_tts")
        }
    }

    fun shutdown() {
        tts?.stop()
        tts?.shutdown()
        tts = null
    }
}
