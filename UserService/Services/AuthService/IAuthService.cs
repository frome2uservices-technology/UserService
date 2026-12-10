using UserService.Entities;
using UserService.Entities.Models;

namespace UserService.Services.AuthService
{
    public interface IAuthService
    {
        Task<TokenResponseDto?> GetAnonymousToken();
        Task<string?> RegisterUserAsync(RegisterUserDto request);
        Task<TokenResponseDto?> GetUserTokenAsync(LoginUserDto request);
        Task<TokenResponseDto?> RefreshTokenAsync(RefreshTokenRequestDto request);
    }
}
