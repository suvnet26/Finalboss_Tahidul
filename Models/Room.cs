using System;
using System.Collections.Generic;
using System.Text;

namespace Finalboss_Tahidul.Models
{
    public class Room
    {
        public int Id { get; set; }
        public string RoomNumber { get; set; } = "";
        public byte Floor { get; set; }
        public bool IsActive { get; set; }
        public int RoomTypeId { get; set; }
        public string? RoomTypeName { get; set; }
        public byte? Capacity { get; set; }
        public decimal? PricePerNight { get; set; }
    }
}
