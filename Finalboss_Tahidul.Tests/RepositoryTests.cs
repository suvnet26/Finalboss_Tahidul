using System.Data;
using Finalboss_Tahidul.Data;
using Finalboss_Tahidul.Models;
using Finalboss_Tahidul.Repositories;
using Xunit;

namespace Finalboss_Tahidul.Tests;

/// <summary>
/// Fake factory: records that a DB connection was requested and throws a
/// sentinel exception, so no real database is needed.
/// If a test sees DbAccessedException, the validation passed and the code
/// moved on to the database. If it sees a validation exception, the code
/// rejected the input before touching the database.
/// </summary>


public class ReservationRepositoryTests
{
    private static readonly DateTime Day = new(2026, 12, 20);

    [Theory]
    [InlineData(0)]   // departure same day as arrival
    [InlineData(-1)]  // departure before arrival
    public void CreateReservation_DepartureNotAfterArrival_ThrowsBeforeTouchingDb(int dayOffset)
    {
        var factory = new FakeConnectionFactory();
        var repo = new ReservationRepository(factory);

        Assert.Throws<ArgumentException>(() =>
            repo.CreateReservation(1, 2, 10, Day, Day.AddDays(dayOffset), 100m));

        Assert.Equal(0, factory.CreateCount);
    }

    [Fact]
    public void CreateReservation_SameDayDifferentTimes_IsRejectedBecauseTimesAreStripped()
    {
        // Arrival 14:00 and departure 18:00 on the same day: raw DateTime
        // comparison would pass, but bookings are per-night, so the
        // repository truncates to .Date and must reject this.
        var factory = new FakeConnectionFactory();
        var repo = new ReservationRepository(factory);

        Assert.Throws<ArgumentException>(() =>
            repo.CreateReservation(1, 2, 10,
                Day.AddHours(14), Day.AddHours(18), 100m));

        Assert.Equal(0, factory.CreateCount);
    }

    [Fact]
    public void CreateReservation_ValidDates_ProceedsToDatabase()
    {
        var factory = new FakeConnectionFactory();
        var repo = new ReservationRepository(factory);

        Assert.Throws<DbAccessedException>(() =>
            repo.CreateReservation(1, 2, 10, Day, Day.AddDays(3), 300m));

        Assert.Equal(1, factory.CreateCount);
    }
}

