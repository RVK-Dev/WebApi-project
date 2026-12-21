using AutoMapper;
using DTO;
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
        IMapper mapper;
        public OrdersController(IOrdersService ordersService, IMapper mapper)
        {
             this.ordersService= ordersService;
            this.mapper = mapper;

        }



        // GET api/<OrdersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderResDTO>> Get(int id)
        {
            Order order = await ordersService.GetOrderById(id);
            if (order == null)
                return NotFound();

            return Ok(mapper.Map<Order, OrderResDTO>(order));
        }

        // POST api/<OrdersController>
        [HttpPost]
        public async Task<ActionResult<OrderResDTO>> Post([FromBody] OrderReqDTO orderReqDTO)
        {
            Order order = mapper.Map<OrderReqDTO, Order>(orderReqDTO);
            if (!await ordersService.SumOfOrdersValidation(order))
            {
                return BadRequest();
            }

            await ordersService.PostOrder(order);
            OrderResDTO orderResDTO = mapper.Map<Order, OrderResDTO>(order);

            return CreatedAtAction(nameof(Get), new { id = orderResDTO.Id }, orderResDTO);

        }

     
    }
}
