namespace MediaUploadApp.Data.Models
{
    public class MediaFile
    {
        public Guid Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string OriginalPath { get; set; } = string.Empty;
        public string OptimizedPath { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        public string FileType { get; set; } = string.Empty;
        public long FileSize { get; set; }

        public override string ToString()
        {
            return $"Id:{Id}, FileName: {FileName}, FileType:({FileType}, FileSize:{FileSize} bytes) - Uploaded at {UploadedAt}";
        }
    }
}
