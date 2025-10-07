using AutoMapper;
using Hangfire;
using MediaUploadApp.Api.DTOs.AuthDto;
using MediaUploadApp.Data.Models.Auth;
using MediaUploadApp.Services.BackgroundJobs;
using MediaUploadApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MediaUploadApp.Api.Controllers
{
    [ApiController] //This attribute makes the controller behave as a web API controller
    [Route("api/[controller]")] //This attribute defines the routing pattern for the controller
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _IauthService;  // Repository for authentication services
        private readonly IMapper _mapper; // Mapper for DTO to Entity conversion
        public readonly IConfiguration _config; // to read Jwt settings from appsettings.json

        public AuthController(IAuthService IauthService, IMapper mapper, IConfiguration config)
        {
            _IauthService = IauthService; // repository handles DB access
            _mapper = mapper; // mapper handles DTO to Entity
            _config = config;  // config handles app settings
        }

        /*---------------------------------Register New User---------------------------------*/
        [HttpPost("register")] // This attribute says: this endpoint responds to HTTP POST requests at "api/Auth/register".
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto registerRequestDto)
        {
            //1. Map DTO to User entity
            var user = _mapper.Map<User>(registerRequestDto);

            //2. Create user in DB
            var createdUser = await _IauthService.CreateUserAsync(user, registerRequestDto.Password);
            if (!createdUser.IsSuccess)
            {
                return BadRequest(new { createdUser.Message, createdUser.ErrorMessage });
            }
            //3.Email job
            BackgroundJob.Enqueue<EmailJob>(x => x.SendWelcomeEmail(user.Email));
            return Ok(new
            {
                createdUser.Message,
                UserId = createdUser.Data?.Id
            });

        }
        /*--------------------------------- Login ---------------------------------*/
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequestDto)
        {
            //1. Find User
            var result = await _IauthService.FindUserAsync(loginRequestDto.Username, loginRequestDto.Password);
            if (!result.IsSuccess)
                return Unauthorized(new { result.Message, result.ErrorMessage });
            //2. Generate tokens
            var accessToken = _IauthService.GenerateAccessToken(result.Data);
            var refreshToken = _IauthService.GenerateRefreshToken();

            //3. Save Refresh token in DB
            await _IauthService.SaveRefreshTokenAsync(result.Data.Id, refreshToken);

            return Ok(new
            {
                result.Message,
                accessToken = accessToken,
                RefreshToken = refreshToken,
                UserId = result.Data.Id,
                Username = result.Data.Username
            });
        }
    }
}