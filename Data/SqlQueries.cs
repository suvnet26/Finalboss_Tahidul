using System;
using System.Collections.Generic;
using System.Text;

namespace Finalboss_Tahidul.Data
{
    // Ten core SQL queries used by the repositories.
    public static class SqlQueries
    {
        public const string AddCustomer = @"
        INSERT INTO Customer (FirstName, LastName, Email, PhoneNumber)
        VALUES (@FirstName, @LastName, @Email, @PhoneNumber);
        SELECT LAST_INSERT_ID();";

        public const string FindCustomerByEmail = @"
        SELECT Id, FirstName, LastName, Email, PhoneNumber
        FROM Customer WHERE Email = @Email;";

        public const string AddRoomType = @"
        INSERT INTO RoomType (Name, Description, Capacity, PricePerNight)
        VALUES (@Name, @Description, @Capacity, @PricePerNight);
        SELECT LAST_INSERT_ID();";

        public const string AddRoom = @"
        INSERT INTO Room (RoomNumber, Floor, IsActive, RoomTypeId)
        VALUES (@RoomNumber, @Floor, @IsActive, @RoomTypeId);
        SELECT LAST_INSERT_ID();";

        public const string GetAllRooms = @"
        SELECT r.Id, r.RoomNumber, r.Floor, r.IsActive, r.RoomTypeId,
               t.Name AS RoomTypeName, t.Capacity, t.PricePerNight
        FROM Room r
        JOIN RoomType t ON t.Id = r.RoomTypeId
        ORDER BY r.RoomNumber;";

        public const string GetAvailableRooms = @"
        SELECT r.Id, r.RoomNumber, r.Floor, r.IsActive, r.RoomTypeId,
               t.Name AS RoomTypeName, t.Capacity, t.PricePerNight
        FROM Room r
        JOIN RoomType t ON t.Id = r.RoomTypeId
        WHERE r.IsActive = TRUE
          AND t.Capacity >= @Guests
          AND NOT EXISTS (
              SELECT 1
              FROM ReservationRoom rr
              WHERE rr.RoomId = r.Id
                AND @Arrival < rr.Departure
                AND @Departure > rr.Arrival
          )
        ORDER BY t.PricePerNight;";

        public const string GetAllReservations = @"
        SELECT res.Id, res.NumGuests, res.CreatedAt, res.CustomerId,
               res.TotalPrice,
               CONCAT(c.FirstName, ' ', c.LastName) AS CustomerName
        FROM Reservation res
        JOIN Customer c ON c.Id = res.CustomerId
        ORDER BY res.CreatedAt DESC;";

        public const string CheckIn = @"
        UPDATE ReservationRoom
        SET ActualCheckIn = NOW()
        WHERE Id = @Id AND ActualCheckIn IS NULL;";

        public const string CheckOut = @"
        UPDATE ReservationRoom
        SET ActualCheckOut = NOW()
        WHERE Id = @Id AND ActualCheckIn IS NOT NULL AND ActualCheckOut IS NULL;";

        public const string AddReview = @"
        INSERT INTO Review (Rating, Comments, CreatedAt, ReservationId)
        VALUES (@Rating, @Comments, NOW(), @ReservationId);
        SELECT LAST_INSERT_ID();";

        public const string GetReviews = @"
        SELECT Id, Rating, Comments, CreatedAt, ReservationId
        FROM Review ORDER BY CreatedAt DESC;";
    }
}
