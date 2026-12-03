package ru.maltsev


import kotlinx.coroutines.sync.Mutex
import kotlinx.coroutines.sync.withLock
import kotlin.math.sqrt

class GameWorld {

    private val mutex = Mutex()

    private val players = mutableMapOf<Int, Player>()
    private val inputs = mutableMapOf<Int, PlayerInput>()

    private var nextPlayerId = 1

    private val speed = 3f

    private data class PlayerInput(
        val dx: Float,
        val dy: Float,
        val updatedAt: Long
    )

    private val colors = listOf(
        "#FF5252",
        "#448AFF",
        "#69F0AE",
        "#FFD740",
        "#E040FB",
        "#FF9100",
        "#18FFFF",
        "#FFFFFF"
    )

    private val spawnPositions = listOf(
        -6f to 3f,
        -2f to 3f,
        2f to 3f,
        6f to 3f,
        -6f to -3f,
        -2f to -3f,
        2f to -3f,
        6f to -3f
    )

    suspend fun connect(name: String): Player? {
        val trimmedName = name.trim()

        require(trimmedName.isNotBlank()) {
            "Name cannot be empty"
        }

        return mutex.withLock {
            val usedColors = players.values
                .map { it.color }
                .toSet()

            val index = colors.indexOfFirst {
                it !in usedColors
            }

            if (index == -1) {
                return@withLock null
            }

            val (x, y) = spawnPositions[index]

            val player = Player(
                id = nextPlayerId++,
                name = trimmedName,
                x = x,
                y = y,
                color = colors[index]
            )

            players[player.id] = player

            player
        }
    }

    suspend fun getPlayer(id: Int): Player? =
        mutex.withLock {
            players[id]
        }

    suspend fun setInput(id: Int, dx: Int, dy: Int) {
        require(dx in -1..1 && dy in -1..1)

        mutex.withLock {
            if (players.containsKey(id)) {
                val x = dx.toFloat()
                val y = dy.toFloat()

                val length = maxOf(
                    1f,
                    sqrt(x * x + y * y)
                )

                inputs[id] = PlayerInput(
                    dx = x / length,
                    dy = y / length,
                    updatedAt = System.nanoTime()
                )
            }
        }
    }

    suspend fun tick(deltaTime: Float): List<Player> =
        mutex.withLock {
            val now = System.nanoTime()

            for (entry in players.entries) {
                val input = inputs[entry.key]
                    ?: continue

                if (now - input.updatedAt > 500_000_000L) {
                    continue
                }

                val player = entry.value

                val updatedPlayer = player.copy(
                    x = (player.x +
                            input.dx * speed * deltaTime)
                        .coerceIn(-7.5f, 7.5f),

                    y = (player.y +
                            input.dy * speed * deltaTime)
                        .coerceIn(-4f, 4f)
                )

                entry.setValue(updatedPlayer)
            }

            players.values.toList()
        }

    suspend fun disconnect(id: Int): Boolean =
        mutex.withLock {
            inputs.remove(id)
            players.remove(id) != null
        }

    suspend fun getPlayers(): List<Player> =
        mutex.withLock {
            players.values.toList()
        }
}



