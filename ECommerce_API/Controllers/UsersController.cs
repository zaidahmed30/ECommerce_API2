using ECommerce_API.DTOs.User;
using ECommerce_API.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUser _user;
        public UsersController(IUser user)
        {
            _user = user;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var result = await _user.GetAllUsers();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(long id)
        {
            var result = await _user.GetUserById(id);
            if (result == null)
            {
                return NotFound("User not found");
            }
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserDTO user)
        {
            long newId = await _user.CreateUser(user);
            return Ok(new
            {
                Message = "User created successfully",
                Id = newId
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(long id, UpdateUserDTO user)
        {
            bool result = await _user.UpdateUser(id, user);
            if (!result)
            {
                return NotFound("User not found");
            }                
            return Ok("User updated successfully");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(long id)
        {
            bool result = await _user.DeleteUser(id);
            if (!result)
            {
                return NotFound("User not found");
            }
            return Ok("User deleted successfully");
        }
    }
}
