package ru.maltsev

import kotlinx.serialization.Serializable

@Serializable
data class Player(
    val id: Int,
    val name: String,
    val x: Float,
    val y: Float,
    val color: String
)