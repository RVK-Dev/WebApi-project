using Entity.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public class ProductsReposetory : IProductsReposetory
    {
        StoreExContext _dbContext;
        public ProductsReposetory(StoreExContext StoreExContext)
        {
            _dbContext = StoreExContext;
        }
     

        public async Task<IEnumerable<Product>> GetProductsAsync( string? name, string? desc
            ,int? minPrice , int? maxPrice , int?[] categoryIds)
        {
            

            //List<Product> products = await query.Skip((position - 1) * skip)
            //    .Take(skip).Include(product => product.Category).ToListAsync();
            //var total = await query.CountAsync();

            return await _dbContext.Products
           .Include(product => product.Category)
           .Where(product =>
           (desc == null ? (true) : (product.Description.Contains(desc)))
           && (name == null ? (true) : (product.ProductName.Contains(name)))
           && ((minPrice == null) ? (true) : (product.Price >= minPrice))
           && ((maxPrice == null) ? (true) : (product.Price <= maxPrice))
           && ((categoryIds.Length == 0) ? (true) : (categoryIds.Contains(product.CategoryId))))
           .OrderBy(product => product.Price).ToListAsync();

           


        }



    }
}
