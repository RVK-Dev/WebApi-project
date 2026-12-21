using Entity;

namespace Service
{
    public interface IRatingService
    {
        Task AddRating(Rating rating);
    }
}