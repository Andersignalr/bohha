const canvas = document.getElementById("game")
const ctx = canvas.getContext("2d")

const tile = 40

function drawGrid() {

    ctx.strokeStyle = "#444"

    for (let x = 0; x < 20; x++) {
        for (let y = 0; y < 15; y++) {

            ctx.strokeRect(
                x * tile,
                y * tile,
                tile,
                tile
            )

        }
    }

}

function drawPlayers() {

    for (let id in players) {

        const p = players[id]

        ctx.fillStyle = "orange"

        ctx.fillRect(
            p.x * tile,
            p.y * tile,
            tile,
            tile
        )

    }

}

function draw() {

    ctx.clearRect(0, 0, canvas.width, canvas.height)

    drawGrid()
    drawPlayers()

    requestAnimationFrame(draw)

}

draw()