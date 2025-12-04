using AutoMapper;
using SidhiApi.DTOs;
using SidhiApi.Models;
using SidhiApi.Mappings;
using SidhiApi.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SidhiApi.DTOs.Auth;


namespace SidhiApi.Services
{
    // AuthService handles user authentication, registration, and user retrieval
    public class AuthService : IAuthService
    {
        private readonly IMongoDbService _mongoService;
        private readonly JwtService _jwtService;
        private readonly IMapper _mapper;

        public AuthService(IMongoDbService mongoService, JwtService jwtService,IMapper mapper)
        {
            _mongoService = mongoService;
            _jwtService = jwtService;
            _mapper = mapper;
        }

        // ---------------- Password Helpers ----------------

        //Hashes the Password using Bcrypt 
        public Task<string> HashPasswordAsync(string plainPassword)
        {
            var hashed = BCrypt.Net.BCrypt.HashPassword(plainPassword);
            return Task.FromResult(hashed);
        }


        // Verifies a plain password against a hashed password using BCrypt
        public Task<bool> VerifyPasswordAsync(string plainPassword, string hashedPassword)
        {
            if (string.IsNullOrEmpty(hashedPassword)) return Task.FromResult(false);
            var ok = BCrypt.Net.BCrypt.Verify(plainPassword, hashedPassword);
            return Task.FromResult(ok);
        }



        // ---------------- LOGIN ----------------
        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto loginRequest)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(loginRequest.Email) || string.IsNullOrWhiteSpace(loginRequest.Password))
                throw new Exception("Email and Password are required.");

            // Retrieve user by email
            var user = await _mongoService.GetUserByEmailAsync(loginRequest.Email);

            // Validate user existence and password
            if (user == null || !await VerifyPasswordAsync(loginRequest.Password, user.Password))
                throw new Exception("Invalid email or password.");
             
            // Generate JWT token
            var token = _jwtService.GenerateToken(user.Id?.ToString(), user.Email, user.Role);

            // Map user → response DTO
            var dto = _mapper.Map<LoginResponseDto>(user);
            dto.Token = token;

            return dto;
        }


    }
}
