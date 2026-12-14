using Finalboss_Tahidul.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finalboss_Tahidul.Interfaces
{
    public interface IRoomRepository
    {
        int AddRoomType(RoomType roomType);
        int AddRoom(Room room);
        IEnumerable<Room> GetAllRooms();
        IEnumerable<Room> GetAvailableRooms(DateTime arrival, DateTime departure, int guests);
    }
}
