using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Entity;
using Entity.Models;
using Repository;
using Service;
using System.Diagnostics.Eventing.Reader;
using AutoMapper;
using DTO;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {

        IPasswordService passwordService;
        IUserService userService;
        IConfiguration configuration;
        IMapper mapper;
        private readonly ILogger<UsersController> logger;
        public UsersController(IUserService userService, IPasswordService passwordService ,
            IConfiguration configuration, ILogger<UsersController> logger , IMapper mapper)
        {
            this.userService = userService;
            this.passwordService = passwordService;
            this.configuration = configuration;
            this.logger = logger;
            this.mapper = mapper;
            logger.LogInformation("the Aplicaition is working ");

        }


        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UserResDTO>> Get(int id)
        {
            User user =  await userService.GetUserById(id);
            if (user != null)
            {
                UserResDTO userResDTO = mapper.Map<User, UserResDTO>(user);
                return Ok(userResDTO);
            }
            else
                return NotFound();
        }

        // POST api/<UsersController>
        //The assignment asks controller actions to use DTOs (for example UserDto), not the entity User
        [HttpPost]
        public async Task<ActionResult<User>> Post([FromBody] UserReqDTO userReqDTO)
        {
            logger.LogInformation("New user sign up. Name: {Name}, Email: {Email}", userReqDTO.Name, userReqDTO.Email);
            
            if (!IsPasswordStrongEnough(userReqDTO.Password))
                return BadRequest();

            User user = mapper.Map<UserReqDTO, User>(userReqDTO);
            await userService.Post(user);
            UserResDTO userResDTO = mapper.Map<User, UserResDTO>(user);

            return CreatedAtAction(nameof(Get), new { id = userResDTO.Id }, userResDTO);
        }

        // POST api/<UsersController>
        [HttpPost("login")]
        public async Task<ActionResult<User>> Post([FromBody] UserLoginDTO userLoginDTO)
        {

            User user =await userService.Post(userLoginDTO);
            if (user != null)
            {
                UserResDTO userResDTO = mapper.Map<User, UserResDTO>(user);
                return Ok(userResDTO);
            }
            else
                return Unauthorized();
        }

        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] UserReqDTO userToUpdate)
        {
            if (!IsPasswordStrongEnough(userToUpdate.Password))
                return BadRequest();


            User user = mapper.Map<UserReqDTO, User>(userToUpdate);

            await userService.Put(id, user);
            return Ok();
        }

        private bool IsPasswordStrongEnough(string password) =>
            passwordService.Post(password) >= configuration.GetValue<int>("PasswordStrong", 3);

       
    }
}

