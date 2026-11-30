using AutoMapper;
using DTO;
using Entity.Models;
using Microsoft.AspNetCore.Mvc;
using Repository;
using Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
      ICategoryService categoryService;
        IMapper mapper;
        public CategoryController(ICategoryService categoryService, IMapper mapper)
        {
            this.categoryService = categoryService;
            this.mapper = mapper;
        }
        // GET: api/<CategoryController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDTO>>> Get()
        {
         

            IEnumerable<Category> categories = await categoryService.GetCategories();

            if (categories != null)
            {
                IEnumerable<CategoryDTO> categoriesDTO= mapper.Map<IEnumerable<Category>, IEnumerable<CategoryDTO>>(categories);
                return Ok(categoriesDTO);
            }
            else
                return NotFound();
        }

   

       
    }
}
