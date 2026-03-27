using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using UserApi.DTOs;
using UserApi.Interfaces;
using UserApi.Models;

namespace UserApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        public UserController(IUserService userService,IMapper mapper)
        {
            _userService = userService;
            _mapper = mapper;
        }
        [HttpGet("GetUsers")]
        public ActionResult<IEnumerable<User>> GetUsers()
        {
            try
            {
                var users = _userService.GetUsers();
                return Ok(users);
            }
            catch(Exception ex)
            {
                return StatusCode(500,$"Internal Server Error - {ex.Message}");
            }
            
        }
        [HttpGet("GetuserByid/{id}")]
        public ActionResult<User>GetUserById(int id)
        {
            try
            {
                var user = _userService.GetUserById(id);
                if(user == null)
                {
                    return NotFound();
                }
                return Ok(user);
            }
            catch(Exception ex)
            {
                return StatusCode(500,$"Internal Server Error - {ex.Message}");
            }
            
        }
        [HttpPost("AddUser")]
        public ActionResult AddUser(CreateUserDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = _mapper.Map<User>(dto);
            var result = _userService.AddUser(user);

            return StatusCode(result.StatusCode, new
            {
                statusCode = result.StatusCode,
                statusMessage = result.StatusMessage,
                data = result.Data
            });
        }
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, UpdateUserDto dto)
        {
             if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = _mapper.Map<User>(dto);
            var result = _userService.UpdateUser(id, user);
            return StatusCode(result.StatusCode, new
            {
                statusCode = result.StatusCode,
                statusMessage = result.StatusMessage,
                data = result.Data
            });
            
            
        }
    }
}