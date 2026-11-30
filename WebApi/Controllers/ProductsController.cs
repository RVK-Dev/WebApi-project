using Entity;
using Entity.Models;
using Microsoft.AspNetCore.Mvc;
using Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {

        IProductsService productsService;

        public ProductsController(IProductsService productsService)
        {
            this.productsService = productsService;
        }

        // GET: api/<ProductsController>
        [HttpGet]

     
        public async Task<ActionResult<(IEnumerable<Product> Items, int TotalCount)>> Get( string?name, string? desc
            , int? minPrice, int? MaxPrice, [FromQuery]  int?[] categoryIds)
        {
            IEnumerable<Product> products = await productsService.GetProductsAsync(name,  desc, minPrice, MaxPrice,categoryIds);
            if (products!= null)
                return Ok(products);
            else
                return NotFound();
        }


    }
}
