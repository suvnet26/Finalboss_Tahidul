using Finalboss_Tahidul.Models;
using Finalboss_Tahidul.Repositories;
using Xunit;

namespace Finalboss_Tahidul.Tests;

public class ReviewRepositoryTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    [InlineData(255)]
    public void AddReview_RatingOutOfRange_ThrowsBeforeTouchingDb(byte rating)
    {
        var factory = new FakeConnectionFactory();
        var repo = new ReviewRepository(factory);
        var review = new Review { Rating = rating, Comments = "x", ReservationId = 1 };

        Assert.Throws<ArgumentOutOfRangeException>(() => repo.AddReview(review));

        Assert.Equal(0, factory.CreateCount);
    }

}