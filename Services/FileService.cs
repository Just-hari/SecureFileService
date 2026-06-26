namespace SecureFileService.Services
{
    public interface IFileService
    {
        Task<bool> UploadFileAsync(Stream fileStream, string fileName);
        Task<Stream> DownloadFileAsync(string fileId);
        Task<bool> DeleteFileAsync(string fileId);
    }

    public class FileService : IFileService
    {
        public Task<bool> UploadFileAsync(Stream fileStream, string fileName)
        {
            throw new NotImplementedException();
        }

        public Task<Stream> DownloadFileAsync(string fileId)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteFileAsync(string fileId)
        {
            throw new NotImplementedException();
        }
    }
}
