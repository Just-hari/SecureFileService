namespace SecureFileService.Models
{
    public class FileRecord
    {
        public int FileId { get; set; }
        public int UserId { get; set; }
        public required string FileName { get; set; }
        public required string FilePath { get; set; }
        public required string FileType { get; set; }
        public DateTime UploadDate { get; set; }
    }
}
