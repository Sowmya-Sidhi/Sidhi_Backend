using Microsoft.AspNetCore.Mvc;
using SidhiApi.DTOs.PasswordReset;
using SidhiApi.Services.Interfaces;

namespace SidhiApi.Controllers
{
    [ApiController]
    [Route("api/password-reset")]
    public class PasswordResetController:ControllerBase
    {
       
            private readonly IPasswordResetService _passwordResetService;
            public PasswordResetController(IPasswordResetService passwordResetService)
            {
                _passwordResetService = passwordResetService;
            }

            //sending Otp
            //Post: api/users/request-reset
            [HttpPost("request-reset")]
            public async Task<IActionResult> RequestPasswordReset([FromBody] RequestPasswordResetDto dto)
            {
                await _passwordResetService.RequestPasswordResetAsync(dto.Email);
                return Ok(new { message = "If an account exists, a reset code has been sent." });
            }


            //verifying the otp 
            // Post: api/users/verify-otp
            [HttpPost("verify-otp")]
            public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpDto dto)
            {
                try
                {
                    await _passwordResetService.VerifyOtpAsync(dto.Email, dto.Otp);
                    return Ok(new { message = "Code verified." });
                }
                catch
                {
                    return BadRequest("Invalid code.");
                }
            }


            // resetting password with otp
            // Post: api/users/reset-password
            [HttpPost("reset-password")]
            public async Task<IActionResult> ResetPasswordWithOtp([FromBody] ResetWithOtpDto dto)
            {
                try
                {
                    await _passwordResetService.ResetPasswordWithOtpAsync(dto.Email, dto.Otp, dto.NewPassword);
                    return Ok(new { message = "Password reset successful." });
                }
                catch
                {
                    return BadRequest("Invalid request or code.");
                }
            }
        }
    }

