using Microsoft.AspNetCore.Mvc;
using UserApi.Interfaces;
using UserApi.Models;

namespace UserApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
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
                return StatusCode(500,"Internal Server Error");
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
                return StatusCode(500,"Internal Server Error");
            }
            
        }
    }
}