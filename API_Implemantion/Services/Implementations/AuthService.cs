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

            var token = await GenerateJwtToken(user);

            return new AuthResponseDto
            {
                Email = user.Email,
                Token = token,
                IsAuthenticated = true,
                Message = "User registered successfully"
            };
        }


        public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user == null || !await _userManager.CheckPasswordAsync(user, loginDto.Password))
                return new AuthResponseDto { IsAuthenticated = false, Message = "Invalid credentials" };
            
            // Jwt
            var token = await GenerateJwtToken(user);

            // refreshToken
            var refreshToken = GenerateRefreshToken();
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiration = DateTime.UtcNow.AddDays(7); // صالح لمدة 7 أيام
            await _userManager.UpdateAsync(user);

            return new AuthResponseDto
            {
                Email = user.Email,
                IsAuthenticated = true,
                Token = token,
                Role = user.Role,
                RefreshToken = refreshToken, 
                Message = "Login successful"
            };
        }

       
        public async Task<AuthResponseDto> RefreshTokenAsync(string token, string refreshToken)
        {
            var user = _userManager.Users.SingleOrDefault(u => u.RefreshToken == refreshToken);

            if (user == null || user.RefreshTokenExpiration < DateTime.UtcNow)
                return new AuthResponseDto { IsAuthenticated = false, Message = "Invalid or expired Refresh Token" };

            var newToken = await GenerateJwtToken(user);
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
                Message = "Token refreshed successfully"
            };
        }


        private async Task<string> GenerateJwtToken(UserAccount user)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Email),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(Convert.ToDouble(_configuration["Jwt:DurationInMinutes"])),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);


        }


        private string GenerateRefreshToken()
        {
            var randomBytes = new byte[64];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
                return Convert.ToBase64String(randomBytes);
            }
        }
    }
}
