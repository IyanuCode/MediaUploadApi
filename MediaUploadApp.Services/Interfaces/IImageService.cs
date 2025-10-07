
using MediaUploadApp.Data.Models;
using MediaUploadApp.Services.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MediaUploadApp.Services.Interfaces
{
    /// <summary>
    /// Interface for image-related operations.
    /// Validates the file
    /// Runs Image Optimization
    /// Keeps MediaRepository simple by focusing it on DB operations only
    /// /// </summary>
    public interface IImageService
    {
        Task<ServiceMessageResponse<MediaFile>> UploadImageAsync(IFormFile formFile);
        Task<FileStreamResult> DownloadImageAsyncById(Guid id, bool optimized = true); //FileStreamResult is used to return a file stream to the client
        Task<ServiceMessageResponse<IEnumerable<MediaFile>>> GetAllMediaFilesAsync();
        Task<ServiceMessageResponse<MediaFile>> DeleteMediaFileAsync(Guid id);
        Task<ServiceMessageResponse<MediaFile>> UpdateMediaFileAsync(Guid id, IFormFile formFile);
    }
}