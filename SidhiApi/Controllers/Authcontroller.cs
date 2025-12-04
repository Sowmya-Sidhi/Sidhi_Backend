using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using SidhiApi.DTOs.Auth;
using SidhiApi.Services;
using SidhiApi.Services.Interfaces;

//API calls for Login,Register,GetUsers,GetCurrentUser


namespace SidhiApi.Controllers
{

        [Route("api/[controller]")]
        [Authorize]
        [ApiController]
        //AuthController handles user authentication and registration.
        public class AuthController : ControllerBase
        {
            
         
            private readonly IAuthService _authService;


            public AuthController(IAuthService authService)
            {
                // Assign injected services to private fields.
                _authService = authService;
            }

            // POST: api/auth/login
            [HttpPost("login")]
            [AllowAnonymous]
            //Objective: Authenticate user and return JWT token.
            public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequest)
            {
                try
                {
                    //call AuthService to handle login logic
                    var response = await _authService.LoginAsync(loginRequest);
                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return BadRequest(ex.Message);
                }
            }


    }
    }

