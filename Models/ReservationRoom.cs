using System;
using System.Collections.Generic;
using System.Text;

namespace Finalboss_Tahidul.Models

{
    public class ReservationRoom
    {
        public int Id { get; set; }
        public int ReservationId { get; set; }
        public int RoomId { get; set; }
        public DateTime? ActualCheckIn { get; set; }
        public DateTime? ActualCheckOut { get; set; }
        public DateTime Arrival { get; set; }
        public DateTime Departure { get; set; }


    }
}
