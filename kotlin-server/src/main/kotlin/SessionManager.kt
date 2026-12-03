package ru.maltsev

import io.ktor.server.websocket.DefaultWebSocketServerSession
import io.ktor.websocket.Frame
import kotlinx.coroutines.currentCoroutineContext
import kotlinx.coroutines.ensureActive
import kotlinx.coroutines.withTimeoutOrNull
import java.util.concurrent.ConcurrentHashMap

class SessionManager {

    private val sessions =
        ConcurrentHashMap<Int, DefaultWebSocketServerSession>()

    fun add(id: Int, session: DefaultWebSocketServerSession) {
        sessions[id] = session
    }

    fun remove(id: Int) {
        sessions.remove(id)
    }

    suspend fun broadcast(message: String) {
        val recipients = sessions.values.toList()

        for (session in recipients) {
            try {
                val sent = withTimeoutOrNull(1000L) {
                    session.send(Frame.Text(message))
                    true
                }

                if (sent == null) {
                    println("Broadcast timeout")
                }
            } catch (e: Exception) {
                currentCoroutineContext().ensureActive()
                println("Broadcast error: ${e.message}")
            }

        }
    }

    fun broadcastSnapshot(message: String) {
        for (session in sessions.values) {
            session.outgoing.trySend(
                Frame.Text(message)
            )
        }
    }

}