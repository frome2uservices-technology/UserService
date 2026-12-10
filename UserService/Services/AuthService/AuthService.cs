using Azure.Core;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using UserService.Constants;
using UserService.Data;
using UserService.Entities;
using UserService.Entities.Models;

namespace UserService.Services.AuthService
{
    public class AuthService(IConfiguration configuration, AppDbContext context) : IAuthService
    {
        public async Task<TokenResponseDto?> GetAnonymousToken()
        {
            var anonUser = new User()
            {
                Id = Guid.NewGuid(),
                MemberId = string.Empty,
                PasswordHash = string.Empty,
                Role = RoleConstants.AnonUser
            };

            return await CreateTokenResponse(anonUser, true);
        }

        public async Task<TokenResponseDto?> GetUserTokenAsync(LoginUserDto request)
        {
            var user = await context.Users.FirstOrDefaultAsync(userData => userData.MemberId == request.MemberId);

            if (user is null)
            {
                return null;
            }

            var isPasswordIncorrect = new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed;

            if (isPasswordIncorrect) 
            {
                return null;
            }

            return await CreateTokenResponse(user, false);
        }

        public async Task<TokenResponseDto?> RefreshTokenAsync(RefreshTokenRequestDto request)
        {
            var user = await ValidateRefreshTokenAsyc(request.MemberId, request.RefreshToken);

            if (user is null)
            {
                return null;
            }

            return await CreateTokenResponse(user, false);
        }

        public async Task<string?> RegisterUserAsync(RegisterUserDto request)
        {
            var userExist = await context.Users.AnyAsync(user => user.MemberId == request.MemberId);

            if (userExist) 
            {
                return null;
            }

            var user = new User();
            var hashedPassword = new PasswordHasher<User>().HashPassword(user, request.Password);

            user.MemberId = request.MemberId;
            user.PasswordHash = hashedPassword;
            user.Role = request.Role;

            context.Users.Add(user);
            await context.SaveChangesAsync();

            return MessageConstants.Success200UserAdded;
        }

        private string CreateToken(User user) 
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.UserData, user.MemberId),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration.GetValue<string>("AppSettings:Token")!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

            var tokenDescriptor = new JwtSecurityToken(
                issuer: configuration.GetValue<string>("AppSettings:Issuer"),
                audience: configuration.GetValue<string>("AppSettings: Audience"),
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(10),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var randomNumberGenerator = RandomNumberGenerator.Create();
            randomNumberGenerator.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        private async Task<string> GenerateAndSaveRefreshTokenAsync(User user)
        {
            var refreshToken = GenerateRefreshToken();
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await context.SaveChangesAsync();
            return refreshToken;
        }

        private async Task<TokenResponseDto?> CreateTokenResponse(User user, bool isAnonUser)
        {
            return new TokenResponseDto
            {
                AccessToken = CreateToken(user),
                RefreshToken = isAnonUser ? GenerateRefreshToken() : await GenerateAndSaveRefreshTokenAsync(user)
            };
        }

        private async Task<User?> ValidateRefreshTokenAsyc(string memberId, string refreshToken)
        {
            var user = await context.Users.FirstOrDefaultAsync(userData => userData.MemberId == memberId);

            if (
                user is null || 
                user.RefreshToken != refreshToken ||
                user.RefreshTokenExpiryTime <= DateTime.UtcNow
            )
            {
                return null;
            }

            return user;
        }
    }
}
