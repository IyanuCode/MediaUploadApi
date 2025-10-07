
using MediaUploadApp.Data.Models;

namespace MediaUploadApp.Data.Interfaces
{
    public interface IMediaFileRepository
    {
        //using 'Task' is link a promise which also help us to work asynchronously
        Task<MediaFile> AddMediaFileAsync(MediaFile mediaFile);
        Task<MediaFile?> GetMediaFileByIdAsync(Guid id);
        Task<IEnumerable<MediaFile>> GetAllMediaFilesAsync();
        Task<MediaFile> UpdateMediaFileAsync(Guid id, MediaFile mediaFile);
        Task<string> DeleteMediaFileAsync(Guid id);

    }
}