using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureFileService.Data;
using SecureFileService.Models;
using System.Security.Claims;

namespace SecureFileService.Controllers
{
    [ApiController]
    [Route("api/files")]
    public class FileController : ControllerBase
    {
        private readonly string _folder = Path.Combine(Directory.GetCurrentDirectory(), "Storage", "uploads");
        private readonly AppDbContext _dbContext;
        private const long MaxAllowedFileSize = 2 * 1024 * 1024;

        public FileController(AppDbContext dbContext)
        {
            _dbContext = dbContext;

            if (!Directory.Exists(_folder))
                Directory.CreateDirectory(_folder);
        }

        [Authorize]
        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized("Invalid user token");

            if (file == null || file.Length == 0)
                return BadRequest("No file provided");

            if (file.Length > MaxAllowedFileSize)
                return BadRequest("File exceeds the 2MB size limit");

            var allowed = new[] { ".pdf", ".png", ".jpg", ".txt" };
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowed.Contains(ext))
                return BadRequest("File type not allowed");

            var storedFileName = Guid.NewGuid().ToString("N") + ext;
            var path = Path.Combine(_folder, storedFileName);

            await using (var stream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var record = new FileRecord
            {
                UserId = userId.Value,
                FileName = Path.GetFileName(file.FileName),
                FilePath = path,
                FileType = ext,
                UploadDate = DateTime.UtcNow
            };

            _dbContext.Files.Add(record);
            await _dbContext.SaveChangesAsync();

            return Ok(new
            {
                message = "Uploaded securely",
                fileId = record.FileId
            });
        }

        [Authorize]
        [HttpGet("download/{fileId:int}")]
        public async Task<IActionResult> Download(int fileId)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized("Invalid user token");

            var fileRecord = await _dbContext.Files.FirstOrDefaultAsync(f => f.FileId == fileId);
            if (fileRecord == null)
                return NotFound("File not found");

            if (fileRecord.UserId != userId.Value)
                return Forbid();

            if (!System.IO.File.Exists(fileRecord.FilePath))
                return NotFound("File not found on disk");

            var bytes = await System.IO.File.ReadAllBytesAsync(fileRecord.FilePath);
            return File(bytes, "application/octet-stream", fileRecord.FileName);
        }

        private int? GetCurrentUserId()
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(idClaim))
                return null;

            if (!int.TryParse(idClaim, out var userId))
                return null;

            return userId;
        }
    }
}