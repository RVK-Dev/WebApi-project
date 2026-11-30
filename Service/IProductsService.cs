using Entity.Models;

namespace Service
{
    public interface IProductsService
    {
       
   
        Task<IEnumerable<Product>> GetProductsAsync(string? name, string? desc
           , int? minPrice, int? MaxPrice, int?[] categoryIds);
    }
}