using Entity.Models;

namespace Repository
{
    public interface IProductsReposetory
    {
        
        
        Task<IEnumerable<Product>> GetProductsAsync(string? name, string? desc
           , int? minPrice, int? MaxPrice, int?[] categoryIds);
    }
}