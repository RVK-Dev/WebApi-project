using Entity.Models;
using Microsoft.AspNetCore.Mvc;
using Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        IOrdersService ordersService;
        public OrdersController(IOrdersService ordersService)
        {
             this.ordersService= ordersService;
        }



        // GET api/<OrdersController>/5
        [HttpGet("{id}")]
        public async Task<Order> Get(int id)
        {
            return await ordersService.GetOrderById(id);
        }

        // POST api/<OrdersController>
        [HttpPost]
        public async Task<ActionResult<Order>> Post([FromBody] Order order)
        {
            await ordersService.PostOrder(order);
            return CreatedAtAction(nameof(Get), new { id = order.Id }, order);

        }

     
    }
}
