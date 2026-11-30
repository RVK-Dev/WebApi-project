using Microsoft.AspNetCore.Mvc;
using Zxcvbn;
using Entity;
using Repository;
using Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PasswordController : ControllerBase
    {
        IPasswordService passwordService;
        public PasswordController(IPasswordService passwordService)
        {
            this.passwordService = passwordService;
        }
       

        // POST api/<PasswordController>
        [HttpPost]
        public IActionResult Post([FromBody] string password)
        {
            int res = passwordService.Post(password);
            return Ok(res);
        }

    }
}
