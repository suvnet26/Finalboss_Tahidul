using Dapper;
using Finalboss_Tahidul.Data;
using Finalboss_Tahidul.Interfaces;
using Finalboss_Tahidul.Models;


namespace Finalboss_Tahidul.Repositories;

public class RoomRepository : IRoomRepository
{
    private readonly IDbConnectionFactory _factory;
    public RoomRepository(IDbConnectionFactory factory) => _factory = factory;

    public int AddRoomType(RoomType roomType)
    {
        using var db = _factory.CreateConnection();
        return db.QuerySingle<int>(SqlQueries.AddRoomType, roomType);
    }

    public int AddRoom(Room room)
    {
        using var db = _factory.CreateConnection();
        return db.QuerySingle<int>(SqlQueries.AddRoom, room);
    }

    public IEnumerable<Room> GetAllRooms()
    {
        using var db = _factory.CreateConnection();
        return db.Query<Room>(SqlQueries.GetAllRooms).ToList();
    }

    public IEnumerable<Room> GetAvailableRooms(DateTime arrival, DateTime departure, int guests)
    {
        using var db = _factory.CreateConnection();
        return db.Query<Room>(SqlQueries.GetAvailableRooms,
            new { Arrival = arrival, Departure = departure, Guests = guests }).ToList();
    }
}
