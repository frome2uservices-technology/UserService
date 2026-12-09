using UserService.Entities.Models;

namespace UserService.Services.AuthService
{
    public class AuthService(IConfiguration configuration) : IAuthService
    {
        public Task<string?> LoginAsync(LoginUserDto request)
        {
            throw new NotImplementedException();
        }

        public async Task<string?> RegisterAsync(RegisterUserDto request)
        {
            throw new NotImplementedException();
        }
    }
}
