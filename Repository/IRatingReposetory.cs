using Entity;

namespace Repository
{
    public interface IRatingReposetory
    {
        Task AddRating(Rating rating);
    }
}