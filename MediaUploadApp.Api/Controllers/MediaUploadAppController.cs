using MediaUploadApp.Data.Interfaces;
using MediaUploadApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MediaUploadApp.Api.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/media")]
    public class MediaUploadAppController : ControllerBase
    {
        /*-------------- D I---------------------------------------------- */
        private readonly IImageService _imageService;
        private readonly IMediaFileRepository _mediaFileRepository;

        public MediaUploadAppController(IImageService imageService, IMediaFileRepository mediaFileRepository)
        {
            _imageService = imageService; // Dependency Injection (DI) to get an instance of IImageService
            _mediaFileRepository = mediaFileRepository; // Dependency Injection (DI) to get an instance of IMediaFileRepository          
        }

        /*---------------------------UploadMedia-------------------------------- */
        [HttpPost("upload")]
        public async Task<IActionResult> UploadMedia(IFormFile formFile)
        {
            var result = await _imageService.UploadImageAsync(formFile);

            if (result.IsSuccess)
            {
                return Ok(new { result.Message, }); // Return 200 OK with the result if successful
            }
            else
            {
                return BadRequest(result); // Return 400 Bad Request with the result if there's an error
            }
        }


        /*---------------------------GetMediaFileById-------------------------------- */
        [HttpGet("{id}")]
        [ResponseCache(Duration = 60)] // Cache for 60 seconds
        public async Task<IActionResult> Download(Guid id, bool optimized = true) // Default to true to serve optimized images, and Guid id for globally unique identifiers which is a type and 128 bit integer
        {
            var fileStreamResult = await _imageService.DownloadImageAsyncById(id, optimized); // Call the service to get the file stream result which is the image file
            if (fileStreamResult == null)
            {
                return NotFound("File not found.");
            }
            return fileStreamResult;
        }

        /*---------------------------GetAllMediaFiles-------------------------------- */
        [HttpGet]
        [ResponseCache(Duration = 60)] // Cache for 60 seconds
        public async Task<IActionResult> GetAllMediaFiles()
        {
            var result = await _imageService.GetAllMediaFilesAsync();
            if (result.IsSuccess)
            {
                return Ok(result); // Return 200 OK with the result if successful
            }
            else
            {
                return BadRequest(result); // Return 400 Bad Request with the result if there's an error
            }
        }

        /*---------------------------DeleteMediaFile-------------------------------- */
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMediaFile(Guid id)
        {
            var result = await _imageService.DeleteMediaFileAsync(id);
            if (result.IsSuccess)
            {
                return Ok(new { result.Message, }); // Return 200 OK with the result if successful
            }
            else
            {
                return BadRequest(result); // Return 400 Bad Request with the result if there's an error
            }
        }

        /*---------------------------UpdateMediaFile-------------------------------- */
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMediaFile(Guid id, IFormFile formFile)
        {
            var result = await _imageService.UpdateMediaFileAsync(id, formFile);
            if (result.IsSuccess)
            {
                return Ok(new { result.Message, }); // Return 200 OK with the result if successful
            }
            else
            {
                return BadRequest(result); // Return 400 Bad Request with the result if there's an error
            }
        }

    }
}