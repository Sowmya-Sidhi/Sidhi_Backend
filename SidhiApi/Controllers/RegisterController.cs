using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using SidhiApi.DTOs.Auth;
using SidhiApi.Services;
using SidhiApi.Services.Interfaces;

namespace SidhiApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegisterController :ControllerBase
    {
        private readonly IRegisterService _register;

        public RegisterController(IRegisterService registerService)
        {
            _register = registerService;
        }
        // POST: api/auth/register
        [HttpPost]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto registerRequest)
        {
            try
            {
                var message = await _register.RegisterAsync(registerRequest);
                return Ok(new { Message = message });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
