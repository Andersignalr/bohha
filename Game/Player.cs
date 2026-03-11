using System.Net.WebSockets;

namespace Server.Game;

public class Player
{
    public string Id { get; set; }
    public string Name { get; set; }

    public int X { get; set; }
    public int Y { get; set; }

    public WebSocket Socket { get; set; }

    public Room Room { get; set; }
}