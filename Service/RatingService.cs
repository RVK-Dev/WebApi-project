using Entity;
using Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public class RatingService : IRatingService
    {
        IRatingReposetory ratingReposetory;

        public RatingService(IRatingReposetory ratingReposetory)
        {
            this.ratingReposetory = ratingReposetory;
        }

        public async Task AddRating(Rating rating)
        {
            await ratingReposetory.AddRating(rating);
        }

    }
}
