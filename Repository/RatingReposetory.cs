using Entity;
using Entity.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public class RatingReposetory : IRatingReposetory
    {
        StoreExContext db;
        public RatingReposetory(StoreExContext StoreExContext)
        {
            db = StoreExContext;
        }


        public async Task AddRating(Rating rating)
        {
            await db.Ratings.AddAsync(rating);
            await db.SaveChangesAsync();
        }


    }
}
