
namespace MediaUploadApp.Api.DTOs
{
    public class DtoResponseMessage
    {
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }
        public string? ErrorMessage { get; set; }

        //public object Data { get; set; }


        
    }
}