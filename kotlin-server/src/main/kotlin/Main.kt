package ru.maltsev

import io.ktor.server.application.*
import io.ktor.server.engine.*
import io.ktor.server.netty.*
import io.ktor.server.response.*
import io.ktor.server.routing.*
import io.ktor.server.websocket.*
import io.ktor.websocket.*
import kotlinx.coroutines.NonCancellable
import kotlinx.coroutines.withContext
import kotlinx.serialization.SerializationException
import kotlinx.serialization.json.Json
import kotlinx.coroutines.launch
import kotlinx.coroutines.delay
import kotlinx.coroutines.isActive

fun main() {
    val world = GameWorld()
    val sessions = SessionManager()

    val json = Json {
        encodeDefaults = true
    }

    embeddedServer(
        factory = Netty,
        host = "0.0.0.0",
        port = 8080
    ) {
        install(WebSockets) {
            pingPeriodMillis = 10_000L
            timeoutMillis = 10_000L
            maxFrameSize = 4096L
        }

        launch {
            while (isActive) {
                val players = world.tick(0.05f)

                val snapshot = WorldSnapshot(
                    players = players
                )

                sessions.broadcastSnapshot(
                    json.encodeToString(snapshot)
                )

                delay(50L)
            }
        }

        routing {
            get("/") {
                call.respondText("Game server is running!")
            }

            webSocket("/game") {
                var playerId: Int? = null

                suspend fun sendError(message: String) {
                    val response = ErrorResponse(message = message)
                    send(Frame.Text(json.encodeToString(response)))
                }

                try {
                    for (frame in incoming) {
                        if (frame !is Frame.Text) {
                            continue
                        }

                        val request = try {
                            json.decodeFromString<ClientMessage>(
                                frame.readText()
                            )
                        } catch (e: SerializationException) {
                            sendError("Invalid JSON")
                            continue
                        }

                        when (request.type) {
                            "join" -> {
                                if (playerId != null) {
                                    sendError("Already joined")
                                    continue
                                }

                                val name = request.name?.trim()

                                if (name.isNullOrBlank() ||
                                    name.length > 20
                                ) {
                                    sendError("Invalid name")
                                    continue
                                }

                                val player = world.connect(name)

                                if (player == null) {
                                    sendError("Server is full")
                                    continue
                                }

                                playerId = player.id

                                val response = JoinedResponse(
                                    id = player.id,
                                    name = player.name
                                )

                                send(Frame.Text(
                                    json.encodeToString(response)
                                ))

                                sessions.add(player.id, this)

                                println("Player joined: $player")
                            }

                            "chat" -> {
                                val id = playerId

                                if (id == null) {
                                    sendError("Join the game first")
                                    continue
                                }

                                val text = request.text?.trim()

                                if (text.isNullOrBlank() ||
                                    text.length > 150
                                ) {
                                    sendError("Invalid message")
                                    continue
                                }

                                val player = world.getPlayer(id)
                                    ?: continue

                                val response = ChatResponse(
                                    id = player.id,
                                    name = player.name,
                                    text = text
                                )

                                sessions.broadcast(
                                    json.encodeToString(response)
                                )

                                println("${player.name}: $text")
                            }

                            "move" -> {
                                val id = playerId

                                if (id == null) {
                                    sendError("Join the game first")
                                    continue
                                }

                                val dx = request.dx
                                val dy = request.dy

                                if (dx == null || dy == null ||
                                    dx !in -1..1 || dy !in -1..1
                                ) {
                                    sendError("Invalid movement")
                                    continue
                                }

                                world.setInput(id, dx, dy)
                            }

                            else -> {
                                sendError("Unknown command")
                            }
                        }
                    }
                } finally {
                    val id = playerId

                    if (id != null) {
                        sessions.remove(id)

                        withContext(NonCancellable) {
                            world.disconnect(id)
                        }

                        println("Player disconnected: $id")
                    }
                }
            }
        }
    }.start(wait = true)
}



