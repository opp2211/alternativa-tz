package ru.maltsev

import kotlinx.serialization.Serializable

@Serializable
data class ClientMessage(
    val type: String,
    val name: String? = null,
    val text: String? = null,
    val dx: Int? = null,
    val dy: Int? = null
)

@Serializable
data class JoinedResponse(
    val type: String = "joined",
    val id: Int,
    val name: String
)

@Serializable
data class ErrorResponse(
    val type: String = "error",
    val message: String
)
@Serializable
data class ChatResponse(
    val type: String = "chat",
    val id: Int,
    val name: String,
    val text: String
)
@Serializable
data class WorldSnapshot(
    val type: String = "snapshot",
    val players: List<Player>
)