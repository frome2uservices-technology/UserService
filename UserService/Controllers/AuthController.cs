using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserService.Constants;
using UserService.Entities.Models;
using UserService.Services.AuthService;

namespace UserService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        //Get anonymous token for non user flows
        [HttpGet("getAnonToken")]
        public async Task<ActionResult<string>> GetAnonToken()
        {
            var result = await authService.GetAnonymousToken();

            return StatusCode(StatusCodes.Status200OK, result);
        }

        //Register members from the master list
        [HttpPost("registerUser")]
        public async Task<ActionResult<string>> RegisterUser(RegisterUserDto request) 
        {
            var result = await authService.RegisterUserAsync(request);

            if (result is null)
            {
                return StatusCode(StatusCodes.Status409Conflict, MessageConstants.BadRequest409FailedToRegister);
            }

            return StatusCode(StatusCodes.Status200OK, result);
        }

        //Get user token via login
        [HttpPost("getUserToken")]
        public async Task<ActionResult<TokenResponseDto>> GetUserToken(LoginUserDto request) 
        {
            var result = await authService.GetUserTokenAsync(request);

            if (result is null) 
            {
                return StatusCode(StatusCodes.Status403Forbidden, MessageConstants.BadRequest403FailedToLogin);
            }

            return StatusCode(StatusCodes.Status200OK, result);
        }

        //Refresh the token for logged in users
        [HttpPost("refresh-token")]
        public async Task<ActionResult<TokenResponseDto>> RefreshToken(RefreshTokenRequestDto request)
        {
            var result = await authService.RefreshTokenAsync(request);

            if (
                result is null ||
                result.AccessToken is null ||
                result.RefreshToken is null
            )
            {
                return StatusCode(StatusCodes.Status401Unauthorized, MessageConstants.BadRequest401FailedTorefreshtoken);
            }

            return StatusCode(StatusCodes.Status200OK, result);
        }
    }
}
