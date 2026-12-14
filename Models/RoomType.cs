using System;
using System.Collections.Generic;
using System.Text;

namespace Finalboss_Tahidul.Models
{
    public class RoomType
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public byte Capacity { get; set; }
        public decimal PricePerNight { get; set; }

    }
}
