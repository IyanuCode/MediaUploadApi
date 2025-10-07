namespace MediaUploadApp.Services.Helper
{
    public class ServiceMessageResponse<T>
    {
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }
        public string? ErrorMessage { get; set; }
        public T? Data { get; set; }
        public IEnumerable<T>? DataList { get; set; }   
        
    }
}