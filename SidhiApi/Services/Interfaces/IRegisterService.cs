using SidhiApi.DTOs.Auth;

namespace SidhiApi.Services.Interfaces
{
    public interface IRegisterService
    {
        Task<string> RegisterAsync(RegisterRequestDto dto);

    }
}
