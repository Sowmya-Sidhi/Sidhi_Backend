using Microsoft.AspNetCore.Identity.Data;
using SidhiApi.DTOs;
using System.Threading.Tasks;
using System.Collections.Generic;
using SidhiApi.Models;
using SidhiApi.DTOs.Auth;
using SidhiApi.DTOs.PasswordReset;

namespace SidhiApi.Services.Interfaces
{
    public interface IAuthService
    {
        Task<string> HashPasswordAsync(string password);
        Task<bool> VerifyPasswordAsync(string plainPassword, string hashedPassword);
        Task<LoginResponseDto> LoginAsync(LoginRequestDto dto);
        
    }
}
