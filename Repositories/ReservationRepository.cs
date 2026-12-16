using Dapper;
using Finalboss_Tahidul.Data;
using Finalboss_Tahidul.Interfaces;
using Finalboss_Tahidul.Models;


namespace Finalboss_Tahidul.Repositories;

public class ReservationRepository : IReservationRepository
{
    private readonly IDbConnectionFactory _factory;
    public ReservationRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }
    /*
    public int CreateReservation(int customerId, byte guests, int roomId,
        DateTime arrival, DateTime departure, decimal totalPrice)
    {
        if (departure <= arrival)
            throw new ArgumentException("Departure must be after arrival.");

        using var db = _factory.CreateConnection();
        db.Open();
        using var transaction = db.BeginTransaction();

        // Recheck availability inside the transaction before inserting.
        const string availabilitySql = @"
            SELECT COUNT(*)
            FROM ReservationRoom
            WHERE RoomId = @RoomId
              AND @Arrival < Departure
              AND @Departure > Arrival;";

        var conflicts = db.ExecuteScalar<int>(availabilitySql,
            new { RoomId = roomId, Arrival = arrival, Departure = departure }, transaction);

        if (conflicts > 0)
            throw new InvalidOperationException("This room is already booked for those dates.");

        const string reservationSql = @"
            INSERT INTO Reservation (NumGuests, CreatedAt, CustomerId, TotalPrice)
            VALUES (@Guests, NOW(), @CustomerId, @TotalPrice);
            SELECT LAST_INSERT_ID();";

        int reservationId = db.QuerySingle<int>(reservationSql,
            new { Guests = guests, CustomerId = customerId, TotalPrice = totalPrice }, transaction);

        const string reservationRoomSql = @"
            INSERT INTO ReservationRoom
                (ReservationId, RoomId, ActualCheckIn, ActualCheckOut, Arrival, Departure)
            VALUES (@ReservationId, @RoomId, NULL, NULL, @Arrival, @Departure);";

        db.Execute(reservationRoomSql,
            new { ReservationId = reservationId, RoomId = roomId, Arrival = arrival, Departure = departure },
            transaction);

        transaction.Commit();
        return reservationId;
    }
    */

    public int CreateReservation(int customerId, byte guests, int roomId,
    DateTime arrival, DateTime departure, decimal totalPrice)
    {
        arrival = arrival.Date;
        departure= departure.Date;

        if (departure <= arrival)
            throw new ArgumentException("Departure must be After Arrival");

        using var db=_factory.CreateConnection();
        db.Open();
        using var transaction= db.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);


        //Lock this room's row's. Anyone else booking the same room wait here

        var isActive = db.QuerySingleOrDefault<bool>(
            "SELECT IsActive FROM Room WHERE Id=@RommId FOR UPDATE;",
            new { RommId = roomId }, transaction);

        if (isActive is false)
            throw new InvalidOperationException("Room does not exist.");
        if (isActive == false)
            throw new InvalidOperationException("Room is not active.");

        // 2. Check for overlapping bookings (safe now, because we hold the lock).

        const string availabilitySql = @"
        SELECT COUNT(*)
        FROM ReservationRoom
        WHERE RoomId = @RoomId
          AND @Arrival < Departure
          AND @Departure > Arrival;";

        var conflicts = db.ExecuteScalar<int>(availabilitySql,
            new { RoomId = roomId, Arrival = arrival, Departure = departure }, transaction);

        if (conflicts > 0)
            throw new InvalidOperationException("This room is already booked for those dates.");

        // 3. Insert the reservation and its room.

        const string reservationSql = @"
        INSERT INTO Reservation (NumGuests, CreatedAt, CustomerId, TotalPrice)
        VALUES (@Guests, NOW(), @CustomerId, @TotalPrice);
        SELECT LAST_INSERT_ID();";

        int reservationId = db.QuerySingle<int>(reservationSql,
            new { Guests = guests, CustomerId = customerId, TotalPrice = totalPrice }, transaction);

        const string reservationRoomSql = @"
        INSERT INTO ReservationRoom
            (ReservationId, RoomId, ActualCheckIn, ActualCheckOut, Arrival, Departure)
        VALUES (@ReservationId, @RoomId, NULL, NULL, @Arrival, @Departure);";

        db.Execute(reservationRoomSql,
            new { ReservationId = reservationId, RoomId = roomId, Arrival = arrival, Departure = departure },
            transaction);

        transaction.Commit();
        return reservationId;

    }

    public IEnumerable<Reservation> GetAllReservations()
    {
        using var db = _factory.CreateConnection();
        return db.Query<Reservation>(SqlQueries.GetAllReservations).ToList();
    }

    public bool CheckIn(int reservationRoomId)
    {
        using var db = _factory.CreateConnection();
        return db.Execute(SqlQueries.CheckIn, new { Id = reservationRoomId }) == 1;
    }

    public bool CheckOut(int reservationRoomId)
    {
        using var db = _factory.CreateConnection();
        return db.Execute(SqlQueries.CheckOut, new { Id = reservationRoomId }) == 1;
    }
}
