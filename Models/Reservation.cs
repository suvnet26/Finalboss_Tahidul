using System;
using System.Collections.Generic;
using System.Text;

namespace Finalboss_Tahidul.Models

{
    public class Reservation
    {
        public int Id { get; set; }
        public byte NumGuests { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CustomerId { get; set; }
        public decimal TotalPrice { get; set; }
        public string? CustomerName { get; set; } 
    }
}
