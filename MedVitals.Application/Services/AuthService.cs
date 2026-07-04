using MedVitals.Application.DTOs;
using MedVitals.Application.Interfaces.IRepositories;
using MedVitals.Application.Interfaces.IServices;
using MedVitals.Domain.Models;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace MedVitals.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;

        public AuthService(IUserRepository userRepository, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
        }

        public async Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterRequestDto dto)
        {
            if (await _userRepository.ExistsAsync(dto.Username))
            {
                return ApiResponse<AuthResponseDto>.ErrorResponse("Username is already taken.");
            }

            var passwordHash = HashPassword(dto.Password);

            var user = new AppUser
            {
                Username = dto.Username,
                PasswordHash = passwordHash,
                FullName = dto.FullName,
                Role = dto.Role
            };

            await _userRepository.CreateAsync(user);

            var token = _tokenService.GenerateToken(user);

            var response = new AuthResponseDto
            {
                UserId = user.UserId,
                Username = user.Username,
                FullName = user.FullName,
                Role = user.Role,
                Token = token
            };

            return ApiResponse<AuthResponseDto>.SuccessResponse(response, "User registered successfully.");
        }

        public async Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginRequestDto dto)
        {
            var user = await _userRepository.GetByUsernameAsync(dto.Username);
            if (user == null || !VerifyPassword(dto.Password, user.PasswordHash))
            {
                return ApiResponse<AuthResponseDto>.ErrorResponse("Invalid username or password.");
            }

            var token = _tokenService.GenerateToken(user);

            var response = new AuthResponseDto
            {
                UserId = user.UserId,
                Username = user.Username,
                FullName = user.FullName,
                Role = user.Role,
                Token = token
            };

            return ApiResponse<AuthResponseDto>.SuccessResponse(response, "Login successful.");
        }

        private string HashPassword(string password)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        private bool VerifyPassword(string password, string hashedPassword)
        {
            return HashPassword(password) == hashedPassword;
        }
    }
}
