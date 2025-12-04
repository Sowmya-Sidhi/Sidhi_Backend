using SidhiApi.Services.Interfaces;
using SidhiApi.Models;
using SidhiApi.Helper;

namespace SidhiApi.Services
{
    public class PasswordResetService : IPasswordResetService
    {
        private readonly IMongoDbService _mongoService;
        private readonly IAuthService _authService;
        private readonly IEmailService _emailService;
        private readonly ILogger<PasswordResetService> _logger;

        // OTP config
        private readonly int _otpDigits = 6;
        private readonly int _otpTtlMinutes = 15;
        private readonly int _maxOtpAttempts = 5;

        public PasswordResetService(
            IMongoDbService mongoService,
            IAuthService authService,
            IEmailService emailService,
            ILogger<PasswordResetService> logger)
        {
            _mongoService = mongoService;
            _authService = authService;
            _emailService = emailService;
            _logger = logger;
        }

        public async Task RequestPasswordResetAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required.");

            var user = await _mongoService.GetUserByEmailAsync(email);
            if (user == null)
                return; // always return ok to avoid email enumeration

            var otp = OtpHelper.GenerateNumericOtp(_otpDigits);
            var (hash, salt) = OtpHelper.HashOtp(otp);

            var token = new PasswordResetToken
            {
                UserId = user.Id ?? string.Empty,
                TokenHash = hash,
                Salt = salt,
                ExpiresAt = DateTime.UtcNow.AddMinutes(_otpTtlMinutes),
                Used = false,
                Attempts = 0,
                CreatedAt = DateTime.UtcNow
            };

            await _mongoService.CreatePasswordResetTokenAsync(token);

            var body = $@"<p>Your password reset code is <strong>{otp}</strong>.</p>
                          <p>This code expires in {_otpTtlMinutes} minutes.</p>";

            try
            {
                await _emailService.SendEmailAsync(user.Email, "Password reset code", body);
                _logger.LogInformation("Sent password reset OTP to {Email}", user.Email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send password reset email to {Email}", user.Email);
            }
        }

        public async Task VerifyOtpAsync(string email, string otp)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(otp))
                throw new ArgumentException("Email and OTP are required.");

            var user = await _mongoService.GetUserByEmailAsync(email);
            if (user == null)
                throw new InvalidOperationException("Invalid code.");

            var token = await _mongoService.GetValidPasswordResetTokenAsync(user.Id ?? string.Empty);
            if (token == null || !OtpHelper.VerifyHashedOtp(otp, token.Salt, token.TokenHash))
            {
                if (token != null)
                {
                    await _mongoService.IncrementPasswordResetAttemptsAsync(token.Id);
                    if (token.Attempts + 1 >= _maxOtpAttempts)
                        await _mongoService.MarkPasswordResetTokenUsedAsync(token.Id);
                }
                throw new InvalidOperationException("Invalid code.");
            }
        }

        public async Task ResetPasswordWithOtpAsync(string email, string otp, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(otp) || string.IsNullOrWhiteSpace(newPassword))
                throw new ArgumentException("Required fields are missing.");

            var user = await _mongoService.GetUserByEmailAsync(email);
            if (user == null)
                throw new InvalidOperationException("Invalid request.");

            var token = await _mongoService.GetValidPasswordResetTokenAsync(user.Id ?? string.Empty);
            if (token == null || !OtpHelper.VerifyHashedOtp(otp, token.Salt, token.TokenHash))
            {
                if (token != null)
                {
                    await _mongoService.IncrementPasswordResetAttemptsAsync(token.Id);
                    if (token.Attempts + 1 >= _maxOtpAttempts)
                        await _mongoService.MarkPasswordResetTokenUsedAsync(token.Id);
                }
                throw new InvalidOperationException("Invalid code.");
            }

            var hashed = await _authService.HashPasswordAsync(newPassword);
            await _mongoService.UpdateUserPasswordAsync(user.Id ?? string.Empty, hashed);
            await _mongoService.MarkPasswordResetTokenUsedAsync(token.Id);
        }
    }
}

