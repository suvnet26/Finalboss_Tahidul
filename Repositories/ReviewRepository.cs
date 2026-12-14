using Dapper;
using Finalboss_Tahidul.Data;
using Finalboss_Tahidul.Interfaces;
using Finalboss_Tahidul.Models;


namespace Finalboss_Tahidul.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly IDbConnectionFactory _factory;
    public ReviewRepository(IDbConnectionFactory factory) => _factory = factory;

    public int AddReview(Review review)
    {
        if (review.Rating is < 1 or > 5)
            throw new ArgumentOutOfRangeException(nameof(review.Rating), "Rating must be from 1 to 5.");

        using var db = _factory.CreateConnection();
        return db.QuerySingle<int>(SqlQueries.AddReview, review);
    }

    public IEnumerable<Review> GetReviews()
    {
        using var db = _factory.CreateConnection();
        return db.Query<Review>(SqlQueries.GetReviews).ToList();
    }
}
