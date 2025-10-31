using API_Implemantion.DTOs;
using API_Implemantion.Models;
using API_Implemantion.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace API_Implemantion.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<UserAccount> _userManager;
        private readonly IConfiguration _configuration;

        public AuthService(UserManager<UserAccount> userManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _configuration = configuration;
        }


        public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto)
        {
            var user = new UserAccount
            {
                FullName = registerDto.FullName,
                UserName = registerDto.Email,
                Email = registerDto.Email,
                BirthDate = registerDto.BirthDate,
                Role = "User"
            };

            var result = await _userManager.CreateAsync(user, registerDto.Password);
            
            if (!result.Succeeded)
                return new AuthResponseDto { IsAuthenticated = false, Message = "Registration failed" };

            var (token, expires) = await GenerateJwtToken(user);

            return new AuthResponseDto
            {
                Email = user.Email,
                Token = token,
                IsAuthenticated = true,
                Message = "User registered successfully",
                ExpiresOn = expires
            };
        }


        public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user == null || !await _userManager.CheckPasswordAsync(user, loginDto.Password))
                return new AuthResponseDto { IsAuthenticated = false, Message = "Invalid credentials" };

            var (token, expires) = await GenerateJwtToken(user);

            var refreshToken = GenerateRefreshToken();
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiration = DateTime.UtcNow.AddDays(7);
            await _userManager.UpdateAsync(user);

            return new AuthResponseDto
            {
                Email = user.Email,
                IsAuthenticated = true,
                Token = token,
                Role = user.Role,
                RefreshToken = refreshToken,
                ExpiresOn = expires,
                Message = "Login successful"
            };
        }


        public async Task<AuthResponseDto> RefreshTokenAsync(string token, string refreshToken)
        {
            var user = _userManager.Users.SingleOrDefault(u => u.RefreshToken == refreshToken);

            if (user == null || user.RefreshTokenExpiration < DateTime.UtcNow)
                return new AuthResponseDto { IsAuthenticated = false, Message = "Invalid or expired Refresh Token" };

            var (newToken, expires) = await GenerateJwtToken(user);
            var newRefreshToken = GenerateRefreshToken();

            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiration = DateTime.UtcNow.AddDays(7);
            await _userManager.UpdateAsync(user);

            return new AuthResponseDto
            {
                Email = user.Email,
                IsAuthenticated = true,
                Token = newToken,
                RefreshToken = newRefreshToken,
                Role = user.Role,
                ExpiresOn = expires,
                Message = "Token refreshed successfully"
            };
        }


        private async Task<(string Token, DateTime Expires)> GenerateJwtToken(UserAccount user)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Email),
                new Claim(ClaimTypes.Name, user.FullName ?? string.Empty),
                new Claim(ClaimTypes.Role, user.Role ?? "User"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration["Jwt:DurationInMinutes"]));

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: expires,
                signingCredentials: creds
            );

            return (new JwtSecurityTokenHandler().WriteToken(token), expires);
        }


        private static string GenerateRefreshToken()
        {
            var randomBytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            return Convert.ToBase64String(randomBytes);
        }
    }
}