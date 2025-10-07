

using MediaUploadApp.Services.Interfaces;
using MediaUploadApp.Data.Interfaces;
using MediaUploadApp.Data.Models;
using Microsoft.AspNetCore.Http;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Formats.Png;
using MediaUploadApp.Services.Helper;
using Microsoft.AspNetCore.Mvc;


namespace MediaUploadApp.Services.Repositories
{
    /// <summary>
    /// Keeps MediaRepository simple by focusing it on DB operations only
    // 1. Validate file (extension, size, etc.)
    // 2. Save file to disk
    // 3. Optimize file with SixLabors
    // 4. Create MediaFile entity
    /// </summary>
    public class ImageService : IImageService
    {
        private readonly IMediaFileRepository _mediaFileRepository;
        

        public ImageService(IMediaFileRepository mediaFileRepository)
        {
            _mediaFileRepository = mediaFileRepository;

        }

        /*---------------------------UploadImage-------------------------------- */
        public async Task<ServiceMessageResponse<MediaFile>> UploadImageAsync(IFormFile formFile)
        {
            var response = new ServiceMessageResponse<MediaFile>();
            try
            {
                //1. validation and optimization 
                if (formFile == null || formFile.Length == 0)
                {
                    response.IsSuccess = false;
                    response.Message = "File is null or empty.";
                    return response;
                }
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" }; // Allowed image file extensions
                var extension = Path.GetExtension(formFile.FileName).ToLowerInvariant(); // Get the file extension in lowercase

                if (!allowedExtensions.Contains(extension)) // Check if the file extension is in the list of allowed extensions
                {
                    response.IsSuccess = false;
                    response.Message = "Unsupported file type.";
                    return response;
                }

                //2. Generate a safe file name
                var newFileName = $"{Guid.NewGuid()}{extension}"; // Generate a new unique file name using a GUID
                var filePath = Path.Combine("wwwroot", "uploads", newFileName); // Define the path to save the file

                Directory.CreateDirectory(Path.GetDirectoryName(filePath)!); // Create the directory if it doesn't exist

                //3. Optimize image with SixLabors
                var OptimizedPath = Path.Combine("wwwroot/uploads/optimized", newFileName);// Define the path to save the optimized file
                Directory.CreateDirectory(Path.GetDirectoryName(OptimizedPath)!); // Create the directory if it doesn't exist.

                using (var stream = new FileStream(filePath, FileMode.Create)) // Create a file stream to save the uploaded file
                {
                    await formFile.CopyToAsync(stream); // Copy the uploaded file to the file stream
                }

                using (var image = await Image.LoadAsync(filePath)) // Load the image from the uploaded file
                {

                    if (image.Width > 800)
                    {
                        var ratio = (double)800 / image.Width;
                        var newHeight = (int)(image.Height * ratio);

                        image.Mutate(x => x.Resize(800, newHeight)); // Resize the image to a width of 800 pixels while maintaining the aspect ratio
                    }
                    await image.SaveAsync(OptimizedPath, new PngEncoder()); // Save the optimized image to the specified path pngEncoder is used to save as png format
                }

                //4. Build MediaFile entity
                var mediaFile = new MediaFile
                {
                    FileName = newFileName,
                    OriginalPath = "/uploads/" + newFileName,
                    OptimizedPath = "/uploads/optimized/" + newFileName,
                    FileType = formFile.ContentType,
                    FileSize = formFile.Length,
                    UploadedAt = DateTime.UtcNow
                };

                //5. Save metadata to DB
                var savedFile = await _mediaFileRepository.AddMediaFileAsync(mediaFile);
                response.IsSuccess = true;
                response.Message = "File uploaded successfully.";
                return response;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = $"An error occurred while uploading the file.{ex.Message}";
                response.ErrorMessage = ex.Message;
                return response;
            }
        }

        /*---------------------------DownloadImageById-------------------------------- */
        public async Task<FileStreamResult?> DownloadImageAsyncById(Guid id, bool optimized = true)
        {
            var response = new ServiceMessageResponse<MediaFile>();

            //1. Retrieve media file metadata from the database
            var mediaFile = await _mediaFileRepository.GetMediaFileByIdAsync(id);
            if (mediaFile == null)
            {
                throw new FileNotFoundException($"File with Id:{id} not found in the database.");
            }
            //2. Determine the file path based on whether the optimized version is requested(default is true)
            var filePath = optimized ?
            Path.Combine("wwwroot", mediaFile.OptimizedPath.TrimStart('/'))
            : Path.Combine("wwwroot", mediaFile.OriginalPath.TrimStart('/'));

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"File with Id:{id} not found at path: {filePath}");
            }

            //3. Return the file stream result to the client
            var memory = new MemoryStream(); // Create a memory stream to hold the file data
            using (var stream = new FileStream(filePath, FileMode.Open)) // Open a file stream to read the file from disk
            {
                await stream.CopyToAsync(memory); // Copy the file data to the memory stream
            }

            memory.Position = 0;
            //4. Return the file stream result with the appropriate content type and file name
            return new FileStreamResult(memory, mediaFile.FileType) // Return the file stream result to the client with the correct MIME(Multipurpose Internet Mail Extension) type
            {
                FileDownloadName = mediaFile.FileName
            };
        }

        /*---------------------------GetAllMediaFiles-------------------------------- */
        public async Task<ServiceMessageResponse<IEnumerable<MediaFile>>> GetAllMediaFilesAsync()
        {
            var response = new ServiceMessageResponse<IEnumerable<MediaFile>>();
            try
            {
                var mediaFiles = await _mediaFileRepository.GetAllMediaFilesAsync();
                response.IsSuccess = true;
                response.Message = "Media files retrieved successfully.";
                response.Data = mediaFiles;
                return response;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = $"An error occurred while retrieving media files. {ex.Message}";
                response.ErrorMessage = ex.Message;
                return response;
            }
        }

        /*---------------------------DeleteMediaFile-------------------------------- */
        public async Task<ServiceMessageResponse<MediaFile>> DeleteMediaFileAsync(Guid id)
        {
            var response = new ServiceMessageResponse<MediaFile>();
            try
            {
                //1. Retrieve media file metadata from the database
                var mediaFile = await _mediaFileRepository.GetMediaFileByIdAsync(id);
                if (mediaFile == null)
                {
                    response.IsSuccess = false;
                    response.Message = $"File with Id:{id} not found in the database.";
                    return response;
                }

                //2. Determine the file paths for both original and optimized images
                var originalFilePath = Path.Combine("wwwroot", mediaFile.OriginalPath.TrimStart('/'));
                var optimizedFilePath = Path.Combine("wwwroot", mediaFile.OptimizedPath.TrimStart('/'));

                //3. Delete files from disk if they exist
                if (File.Exists(originalFilePath))
                {
                    File.Delete(originalFilePath);
                }
                if (File.Exists(optimizedFilePath))
                {
                    File.Delete(optimizedFilePath);
                }

                //4. Delete metadata from the database
                await _mediaFileRepository.DeleteMediaFileAsync(id);

                response.IsSuccess = true;
                response.Message = "File deleted successfully.";
                response.Data = mediaFile;
                return response;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = $"An error occurred while deleting the file. {ex.Message}";
                response.ErrorMessage = ex.Message;
                return response;
            }

        }

        //---------------------------UpdateMediaFile--------------------------------
        public async Task<ServiceMessageResponse<MediaFile>> UpdateMediaFileAsync(Guid id, IFormFile formFile)
        {
            var response = new ServiceMessageResponse<MediaFile>();
            try
            {
                //1. Retrieve existing media file metadata from the database
                var existingMediaFile = await _mediaFileRepository.GetMediaFileByIdAsync(id);
                if (existingMediaFile == null)
                {
                    response.IsSuccess = false;
                    response.Message = $"File with Id:{id} not found in the database.";
                    return response;
                }

                //2. Delete existing files from disk
                var originalFilePath = Path.Combine("wwwroot", existingMediaFile.OriginalPath.TrimStart('/'));
                var optimizedFilePath = Path.Combine("wwwroot", existingMediaFile.OptimizedPath.TrimStart('/'));

                if (File.Exists(originalFilePath))
                {
                    File.Delete(originalFilePath);
                }
                if (File.Exists(optimizedFilePath))
                {
                    File.Delete(optimizedFilePath);
                }

                //3. Upload new image (reuse the upload logic)
                var uploadResponse = await UploadImageAsync(formFile);
                if (!uploadResponse.IsSuccess)
                {
                    return uploadResponse; // Return the error response from the upload operation
                }

                var newMediaFile = uploadResponse.Data;

                //4. Update existing media file metadata with new values
                existingMediaFile.FileName = newMediaFile.FileName;
                existingMediaFile.OriginalPath = newMediaFile.OriginalPath;
                existingMediaFile.OptimizedPath = newMediaFile.OptimizedPath;
                existingMediaFile.FileType = newMediaFile.FileType;
                existingMediaFile.FileSize = newMediaFile.FileSize;
                existingMediaFile.UploadedAt = DateTime.UtcNow;

                //5. Save updated metadata to the database
                var updatedMediaFile = await _mediaFileRepository.UpdateMediaFileAsync(id, existingMediaFile);

                response.IsSuccess = true;
                response.Message = "File updated successfully.";
                response.Data = updatedMediaFile;
                return response;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = $"An error occurred while updating the file. {ex.Message}";
                response.ErrorMessage = ex.Message;
                return response;
            }
        }

        

    }
}