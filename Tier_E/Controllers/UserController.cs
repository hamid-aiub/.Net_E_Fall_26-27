using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tier_E.BLL.Services;
using Tier_E.DAL.Model;

namespace Tier_E.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userService.GetUsers();
            return Ok(users);
        }

        [HttpPost]
public async Task<IActionResult> CreateUser([FromBody] User user)
        {
            await _userService.CreateUser(user);
            return CreatedAtAction(nameof(GetUsers), new { id = user.id }, user);
        }
    }
}
