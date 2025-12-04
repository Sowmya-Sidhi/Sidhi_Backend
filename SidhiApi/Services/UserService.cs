using AutoMapper;
using SidhiApi.DTOs.User;
using SidhiApi.Services.Interfaces;
using SidhiApi.Models;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace SidhiApi.Services
{
    public class UserService : IUserService
    {
        private readonly IMongoDbService _mongoService;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserService(
            IMongoDbService mongoService,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor)
        {
            _mongoService = mongoService;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }

        // Get all users
        public async Task<List<UserDto>> GetUsersAsync()
        {
            var users = await _mongoService.GetAllUsersAsync();
            return users.Select(u => _mapper.Map<UserDto>(u)).ToList();
        }

        // Get user by email
        public async Task<UserDto> GetUserByEmailAsync(string email)
        {
            var user = await _mongoService.GetUserByEmailAsync(email);
            if (user == null) return null;
            return _mapper.Map<UserDto>(user);
        }

        // Get current logged-in user
        public async Task<UserDto> GetCurrentUserAsync()
        {
            var email = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Email)
                        ?? _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Name)
                        ?? _httpContextAccessor.HttpContext?.User?.FindFirstValue("unique_name");

            if (string.IsNullOrEmpty(email))
                return null; // Not authenticated

            return await GetUserByEmailAsync(email);
        }

        // Optional: Get current user's ID
        public string GetCurrentUserId()
        {
            return _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier)
                   ?? _httpContextAccessor.HttpContext?.User?.FindFirstValue("sub")
                   ?? string.Empty;
        }
    }
}
