using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagementD.Models
{
    public class Review
    {
        public int Id { get; set; }
        public byte Rating { get; set; }
        public string Comments { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public int ReservationId { get; set; }
    }
}
