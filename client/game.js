const players = {}

let myX = 5
let myY = 5

// MOVIMENTO
window.addEventListener("keydown", e => {

    if (e.key === "w") myY--
    if (e.key === "s") myY++
    if (e.key === "a") myX--
    if (e.key === "d") myX++

    if (["w", "a", "s", "d"].includes(e.key)) {

        send({
            type: "move",
            x: myX,
            y: myY
        })

    }

})

// CHAT
const chat = document.getElementById("chat")

chat.addEventListener("keydown", e => {

    if (e.key === "Enter") {

        send({
            type: "chat",
            text: chat.value
        })

        chat.value = ""

    }

})


// MENSAGENS DO SERVIDOR
function handleServer(data) {

    console.log("handleServer:", data)

    if (data.type === "move") {

        if (!players[data.id])
            players[data.id] = {}

        players[data.id].x = data.x
        players[data.id].y = data.y

        console.log("players:", players)

    }

}