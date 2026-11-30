using AutoMapper;
using DTO;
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
        IMapper mapper;

        public ProductsController(IProductsService productsService, IMapper mapper)
        {
            this.productsService = productsService;
            this.mapper = mapper;
        }

        // GET: api/<ProductsController>
        [HttpGet]

     
        public async Task<ActionResult<IEnumerable<ProductResDTO>>> Get( string?name, string? desc
            , int? minPrice, int? MaxPrice, [FromQuery]  int?[] categoryIds)
        {
            IEnumerable<Product> products = await productsService.GetProductsAsync(name,  desc, minPrice, MaxPrice,categoryIds);




            if (products != null)
            {
                IEnumerable<ProductResDTO> productResDTO = mapper.Map<IEnumerable<Product>, IEnumerable<ProductResDTO>>(products);

                return Ok(productResDTO);
            }
            else
                return NotFound();
        }


    }
}
