using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SidhiApi.DTOs.User;
using SidhiApi.Services.Interfaces;

namespace SidhiApi.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // GET: api/user/users
        [HttpGet("users")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userService.GetUsersAsync();
            return Ok(users);
        }

        // GET: api/user/current
        [HttpGet("current")]
        public async Task<IActionResult> GetCurrentUser()
        {
            var user = await _userService.GetCurrentUserAsync();
            if (user == null)
                return Unauthorized("User not authenticated.");

            return Ok(user);
        }
    }
}
