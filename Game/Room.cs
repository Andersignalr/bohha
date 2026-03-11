using System.Net.WebSockets;
using System.Text;

namespace Server.Game;

public class Room
{
    public string Id { get; set; }

    public List<Player> Players = new();

    public void AddPlayer(Player player)
    {
        Players.Add(player);
        Console.WriteLine("Player entrou na sala. Total: " + Players.Count);
    }

    public void RemovePlayer(Player player)
    {
        Players.Remove(player);
    }

    public async Task Broadcast(string message)
    {
        Console.WriteLine("Broadcast enviado: " + message);

        var bytes = Encoding.UTF8.GetBytes(message);

        foreach (var player in Players)
        {
            if (player.Socket.State == WebSocketState.Open)
            {
                await player.Socket.SendAsync(
                    bytes,
                    WebSocketMessageType.Text,
                    true,
                    CancellationToken.None
                );
            }
        }
    }
}