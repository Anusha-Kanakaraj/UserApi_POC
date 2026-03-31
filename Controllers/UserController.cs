using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using UserApi.DTOs;
using UserApi.Interfaces;
using UserApi.Models;

namespace UserApi.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        

        public UserController(IUserService userService)
        {
            _userService = userService;
        }
        ///<summary>
        ///Retrieves all users.
        ///</summary>
        [HttpGet("GetAllUsers")]        
        public ActionResult<IEnumerable<User>> GetAllUsers()
        {
            try
            {
                var users = _userService.GetAllUsers();
                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Internal Server Error" });
            }
        }

        ///<summary>
        ///Retrieves a user by ID.
        ///</summary>  
        [HttpGet("{id}")]              
        public ActionResult<User> GetUserById(int id)
        {
            try
            {
                var user = _userService.GetUserById(id);
                if (user == null)
                {
                    return NotFound();
                }
                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Internal Server Error" });
            }

        }

        ///<summary>
        ///Creates a new user.
        ///</summary>
        [HttpPost("AddUser")]        
        public ActionResult AddUser(CreateUserDto dto)
        {
            if (!ModelState.IsValid) 
            {
                return BadRequest(ModelState);
            }                

            
            var result = _userService.AddUser(dto);

            return StatusCode(result.StatusCode, new
            {
                statusCode = result.StatusCode,
                statusMessage = result.StatusMessage,
                data = result.Data
            });
        }

        ///<summary>
        ///Updates an existing user.
        ///</summary>
        ///<param name="id">User ID</param>
        [HttpPut("{id}")]        
        public IActionResult UpdateUser(int id, UpdateUserDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = _userService.UpdateUser(id, dto);

            return StatusCode(result.StatusCode, new
            {
                statusCode = result.StatusCode,
                statusMessage = result.StatusMessage,
                data = result.Data
            });

        }
    }
}