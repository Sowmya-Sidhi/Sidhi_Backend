using AutoMapper;
using SidhiApi.DTOs.Auth;
using SidhiApi.Models;
using SidhiApi.Services.Interfaces;

namespace SidhiApi.Services
{
    public class RegisterService:IRegisterService
    {
        private readonly IMongoDbService _mongoService;
        private readonly IMapper _mapper;
        private readonly IAuthService _authService;

        public RegisterService(IMongoDbService mongoService, IMapper mapper, IAuthService authService)
        {
            _mongoService = mongoService;
            _mapper = mapper;
            _authService = authService;
        }


        // ---------------- REGISTER ----------------
        public async Task<string> RegisterAsync(RegisterRequestDto registerRequest)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(registerRequest.Email) || string.IsNullOrWhiteSpace(registerRequest.Password))
                throw new Exception("Email and Password are required.");

            // Check if user already exists
            if (await _mongoService.IsUserExistsAsync(registerRequest.Email))
                throw new Exception("User with this email already exists.");

            // Hash password and create new user
            var hashedPassword = await _authService.HashPasswordAsync(registerRequest.Password);

            var newUser = _mapper.Map<User>(registerRequest);
            newUser.Password = hashedPassword;    // ← IMPORTANT
      

            // Save new user to database
            await _mongoService.AddUserAsync(newUser);

            return "User registered successfully.";
        }
    }
}
