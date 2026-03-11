const socket = new WebSocket("ws://localhost:5103/ws")

socket.onopen = () => {
    console.log("Conectado ao servidor")
}

socket.onmessage = e => {

    console.log("Recebido do servidor:", e.data)

    const data = JSON.parse(e.data)

    handleServer(data)

}

function send(data) {
    socket.send(JSON.stringify(data))
}