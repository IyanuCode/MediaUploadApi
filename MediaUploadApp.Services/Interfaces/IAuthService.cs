
using MediaUploadApp.Data.Models;
using MediaUploadApp.Data.Models.Auth;
using MediaUploadApp.Services.Helper;

namespace MediaUploadApp.Services.Interfaces
{
    public interface IAuthService
    {
        Task<ServiceMessageResponse<User>> CreateUserAsync(User user, string password);
        Task<ServiceMessageResponse<User>> FindUserAsync(string Username, string Password);
        string GenerateAccessToken(User user);
        string GenerateRefreshToken();
        Task SaveRefreshTokenAsync(int UserId, string refreshToken);
    }
}