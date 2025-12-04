using SidhiApi.DTOs.User;

namespace SidhiApi.Services.Interfaces
{
    public interface IUserService
    {
        Task<List<UserDto>> GetUsersAsync();
        Task<UserDto> GetUserByEmailAsync(string email);
        Task<UserDto> GetCurrentUserAsync();
    }
}
