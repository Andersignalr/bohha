using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using Server.Game;
using Server.Network;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseWebSockets();

app.Map("/ws", async context =>
{
    if (!context.WebSockets.IsWebSocketRequest)
    {
        context.Response.StatusCode = 400;
        return;
    }

    var socket = await context.WebSockets.AcceptWebSocketAsync();

    var room = RoomManager.GetRoom("lobby");

    var player = new Player
    {
        Id = Guid.NewGuid().ToString(),
        Name = "User" + Random.Shared.Next(1000),
        X = 5,
        Y = 5,
        Socket = socket
    };

    room.AddPlayer(player);

    Console.WriteLine("Player entrou na sala. Total: " + room.Players.Count);

    var buffer = new byte[1024];

    while (socket.State == WebSocketState.Open)
    {
        var result = await socket.ReceiveAsync(buffer, CancellationToken.None);

        var msg = Encoding.UTF8.GetString(buffer, 0, result.Count);

        Console.WriteLine("Mensagem recebida: " + msg);

        if (string.IsNullOrWhiteSpace(msg))
            continue;

        ClientMessage? data = null;

        try
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            data = JsonSerializer.Deserialize<ClientMessage>(msg, options);
        }
        catch
        {
            Console.WriteLine("JSON inválido recebido");
            continue;
        }

        if (data == null)
            continue;

        Console.WriteLine("Data:" + data.Type);

        switch (data.Type)
        {
            case "move":
                {
                    Console.WriteLine("move dentro do switch");
                    player.X = data.X;
                    player.Y = data.Y;

                    var msgOut = JsonSerializer.Serialize(new
                    {
                        type = "move",
                        id = player.Id,
                        x = player.X,
                        y = player.Y
                    });

                    await room.Broadcast(msgOut);
                }
                break;

            case "chat":
                {
                    var msgOut = JsonSerializer.Serialize(new
                    {
                        type = "chat",
                        name = player.Name,
                        text = data.Text
                    });

                    await room.Broadcast(msgOut);
                }
                break;
        }
    }

    room.RemovePlayer(player);
});

app.Run();