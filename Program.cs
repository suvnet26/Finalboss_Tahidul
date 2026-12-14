
using MySqlConnector;
using Finalboss_Tahidul.Data;
using Finalboss_Tahidul.Models;
using Finalboss_Tahidul.Interfaces;
using Finalboss_Tahidul.Repositories;

internal class Program
{
    private static void Main()
    {
       

        const string connectionString =
            "Server=comet-direct.usbx.me;Port=17815;Database=yh_tahidul_HotelSystem;User=yh_tahidul;Password=pptQRS5vST98rT;";
        // "Server=;Port=;Database=yh_tahidul_HotelSystem;User=l;Password=;";


        using var connection = new MySqlConnection(connectionString);
        connection.Open();
        Console.WriteLine("Checking");
        IDbConnectionFactory connectionFactory = new MySqlConnectionFactory(connectionString);
        ICustomerRepository customers = new CustomerRepository(connectionFactory);
        IRoomRepository rooms = new RoomRepository(connectionFactory);
        IReservationRepository reservations = new ReservationRepository(connectionFactory);
        IReviewRepository reviews = new ReviewRepository(connectionFactory);



        while (true)
        {
            Console.WriteLine("\n=== HOTEL MANAGEMENT ===");
            Console.WriteLine("1. Add customer");
            Console.WriteLine("2. Find customer by email");
            Console.WriteLine("3. List all rooms");
            Console.WriteLine("4. Find available rooms");
            Console.WriteLine("5. List reservations");
            Console.WriteLine("6. Check in");
            Console.WriteLine("7. Check out");
            Console.WriteLine("8. Add review");
            Console.WriteLine("9. Add Room");

            Console.WriteLine("0. Exit");
            Console.Write("Choose: ");

            try
            {
                switch (Console.ReadLine())
                {
                    case "1":
                        var customer = new Customer
                        {
                            FirstName = Read("First name: "),
                            LastName = Read("Last name: "),
                            Email = Read("Email: "),
                            PhoneNumber = Read("Phone: ")
                        };
                        Console.WriteLine($"Customer created. ID: {customers.Add(customer)}");
                        break;

                    case "2":
                        var found = customers.GetByEmail(Read("Email: "));
                        Console.WriteLine(found is null
                            ? "Customer not found."
                            : $"{found.Id}: {found.FirstName} {found.LastName} – {found.Email}");
                        break;

                    case "3":
                        foreach (var room in rooms.GetAllRooms())
                            Console.WriteLine($"{room.Id} | Room {room.RoomNumber} | {room.RoomTypeName} | {room.PricePerNight:C} | Active: {room.IsActive}");
                        break;

                    case "4":
                        var arrival = DateTime.Parse(Read("Arrival (yyyy-MM-dd): "));
                        var departure = DateTime.Parse(Read("Departure (yyyy-MM-dd): "));
                        int guests = int.Parse(Read("Number of guests: "));
                        foreach (var room in rooms.GetAvailableRooms(arrival, departure, guests))
                            Console.WriteLine($"{room.Id} | Room {room.RoomNumber} | {room.RoomTypeName} | {room.PricePerNight:C}/night");
                        break;

                    case "5":
                        foreach (var reservation in reservations.GetAllReservations())
                            Console.WriteLine($"{reservation.Id} | {reservation.CustomerName} | {reservation.NumGuests} guests | {reservation.TotalPrice:C}");
                        break;

                    case "6":
                        Console.WriteLine(reservations.CheckIn(int.Parse(Read("ReservationRoom ID: ")))
                         ? "Check-in registered." : "Could not check in. Check the ID or status.");
                        break;

                    case "7":
                        Console.WriteLine(reservations.CheckOut(int.Parse(Read("ReservationRoom ID: ")))
                         ? "Check-out registered." : "Could not check out. Check the ID or status.");
                        break;

                    case "8":
                        var review = new Review
                        {
                            ReservationId = int.Parse(Read("Reservation ID: ")),
                            Rating = byte.Parse(Read("Rating (1-5): ")),
                            Comments = Read("Comment: "),
                            CreatedAt = DateTime.Now
                        };
                        Console.WriteLine($"Review created. ID: {reviews.AddReview(review)}");
                        break;
                    case "9":

                        var newRoom = new Room
                        {
                            RoomNumber = Read("Room number: "),
                            Floor = byte.Parse(Read("Floor: ")),
                            RoomTypeId = int.Parse(Read("Room type ID (1=Single, 2=Double, 3=Family): ")),
                            IsActive = true
                        };
                        Console.WriteLine($"Room created. ID: {rooms.AddRoom(newRoom)}");
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    private static string Read(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? "";
    }
}

