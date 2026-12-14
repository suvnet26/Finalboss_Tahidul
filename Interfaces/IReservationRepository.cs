using Finalboss_Tahidul.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finalboss_Tahidul.Interfaces
{
    public interface IReservationRepository
    {
        int CreateReservation(int customerId, byte guests, int roomId,
         DateTime arrival, DateTime departure, decimal totalPrice);
        IEnumerable<Reservation> GetAllReservations();
        bool CheckIn(int reservationRoomId);
        bool CheckOut(int reservationRoomId);
    }
}
