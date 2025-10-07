
using MediaUploadApp.Data.Data;
using MediaUploadApp.Data.Interfaces;
using MediaUploadApp.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace MediaUploadApp.Data.Repositories
{
    public class MediaFileRepository : IMediaFileRepository
    {
        // "private readonly" means this field is only set once (in the constructor) and cannot be modified later, ensuring safe and consistent use of DbContext.
        private readonly MediaFileDbContext _dbContext;



        // Constructor for the repository class.
        // Dependency Injection (DI) will automatically pass an instance of EcommerceStoreDbContext when this repository is created.
        public MediaFileRepository(MediaFileDbContext dbContext)
        {
            // Store the injected DbContext instance in the private field "_context" so it can be used later in the repository methods (e.g., for querying or saving data to the database).
            _dbContext = dbContext;
        }


        /*---------------------------AddMedia-------------------------------- */
        public async Task<MediaFile> AddMediaFileAsync(MediaFile mediaFile)
        {
            // Add the new media file to the DbContext
            await _dbContext.MediaFiles.AddAsync(mediaFile);
            // Save changes to the database
            await _dbContext.SaveChangesAsync();
            // Return the added media file (now with its ID populated)
            return mediaFile;          
        }


        /*---------------------------DeleteMedia-------------------------------- */
        public async Task<string> DeleteMediaFileAsync(Guid id)
        {
            var mediaFile = await _dbContext.MediaFiles.FindAsync(id);
            if (mediaFile == null)
            {
                return $"File with Id:{id} does not exist";
            }
            _dbContext.MediaFiles.Remove(mediaFile);
            await _dbContext.SaveChangesAsync();

            return $"File with Id:{id} deleted successfully";
        }

        /*---------------------------GetAllMedia-------------------------------- */
        public async Task<IEnumerable<MediaFile>> GetAllMediaFilesAsync()
        {
            return await _dbContext.MediaFiles.ToListAsync();
        }

        /*---------------------------GetMediaById-------------------------------- */
        public async Task<MediaFile?> GetMediaFileByIdAsync(Guid id)
        {
            return await _dbContext.MediaFiles.FindAsync(id);
        }

        /*---------------------------UpdateMedia-------------------------------- */
        public async Task<MediaFile> UpdateMediaFileAsync(Guid id, MediaFile mediaFile)
        {
            var existingMediaFile = await _dbContext.MediaFiles.FindAsync(id);
            if (existingMediaFile == null)
            {
                //******I want to work on this part later********
                throw new KeyNotFoundException($"File with Id:{id} not found");
            }

            // Update the properties of the existing media file with the new values
            if (!string.IsNullOrEmpty(mediaFile.FileName))
            {
                existingMediaFile.FileName = mediaFile.FileName;
            }
            else
            {
                existingMediaFile.FileName = existingMediaFile.FileName;
            }
                
            if (!string.IsNullOrEmpty(mediaFile.OriginalPath))
            {
                existingMediaFile.OriginalPath = mediaFile.OriginalPath;
            }
            else
            {
                existingMediaFile.OriginalPath = existingMediaFile.OriginalPath;
            }

            if (!string.IsNullOrEmpty(mediaFile.OptimizedPath))
            {
                existingMediaFile.OptimizedPath = mediaFile.OptimizedPath;
            }
            else
            {
                existingMediaFile.OptimizedPath = existingMediaFile.OptimizedPath;
            }

            if (!string.IsNullOrEmpty(mediaFile.FileType))
            {
                existingMediaFile.FileType = mediaFile.FileType;
            }
            else
            {
                existingMediaFile.FileType = existingMediaFile.FileType;
            }

            if (mediaFile.FileSize != 0)
            {
                existingMediaFile.FileSize = mediaFile.FileSize;
            }
            else
            {
                existingMediaFile.FileSize = existingMediaFile.FileSize;
            }

            
                          

            // Save changes to the database
            await _dbContext.SaveChangesAsync();

            return existingMediaFile;
        }
    }
}