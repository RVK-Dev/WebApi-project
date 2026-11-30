using Entity.Models;
using Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public class ProductsService : IProductsService
    {
        IProductsReposetory productsReposetory;

        public ProductsService(IProductsReposetory ProductsReposetory)
        {
            this.productsReposetory = ProductsReposetory;
        }

       
        public async Task<IEnumerable<Product>> GetProductsAsync(string? name, string? desc
            , int? minPrice, int? MaxPrice, int?[] categoryIds)
        {
            return await productsReposetory.GetProductsAsync( name,  desc
            ,  minPrice,  MaxPrice, categoryIds);
        }

    }
}
