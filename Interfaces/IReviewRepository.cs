using Finalboss_Tahidul.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finalboss_Tahidul.Interfaces
{
    public interface IReviewRepository
    {
        int AddReview(Review review);
        IEnumerable<Review> GetReviews();
    }
}
