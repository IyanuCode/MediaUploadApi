

using MediaUploadApp.Data.Models.Auth;

namespace MediaUploadApp.Services.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetAllUserAsync();
    }
}