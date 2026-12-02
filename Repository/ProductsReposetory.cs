using Entity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    //The assignment asks for a product search with LINQ: filter by description, minimum and maximum price and category ids, page with Skip and Take, and return the total count with CountAsync
    public class ProductsReposetory : IProductsReposetory
    {
        StoreExContext _dbContent;
        public ProductsReposetory(StoreExContext StoreExContext)
        {
            _dbContent = StoreExContext;
        }
     

        public async Task<IEnumerable<Product>> GetProductsAsync()
        {
            return await _dbContent.Products.ToListAsync();
        }



    }
}
