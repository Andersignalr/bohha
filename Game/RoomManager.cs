namespace Server.Game;

public static class RoomManager
{
    public static Dictionary<string, Room> Rooms = new();

    public static Room GetRoom(string id)
    {
        if (!Rooms.ContainsKey(id))
        {
            Rooms[id] = new Room { Id = id };
        }

        return Rooms[id];
    }
}