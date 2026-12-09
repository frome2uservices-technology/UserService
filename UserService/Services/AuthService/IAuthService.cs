using UserService.Entities;
using UserService.Entities.Models;

namespace UserService.Services.AuthService
{
    public interface IAuthService
    {
        Task<string?> RegisterAsync(RegisterUserDto request);
        Task<string?> LoginAsync(LoginUserDto request);
    }
}
