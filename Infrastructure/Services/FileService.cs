using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.ComponentModel.DataAnnotations;

namespace Services
{
    public class FileService(IConfiguration configuration)
    {
        private readonly IConfiguration _configuration = configuration;

        private string BasePath => _configuration["FileStorage:BasePath"] ?? throw new InvalidOperationException("File storage path not configured.");
        public async Task<(string FileName, string FullPath)> UploadFile(IFormFile file,string folder, string[] allowedExtensions)
        {
            if (file == null || file.Length == 0)
                throw new ValidationException("File is required.");

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
                throw new ValidationException($"File type '{extension}' is not allowed.");

            string fileName;

            if (folder.Equals("Reports", StringComparison.OrdinalIgnoreCase))
            {
                var random = new Random();
                var candidateNumber = random.Next(10000000, 100000000);
                fileName = $"{candidateNumber}{extension}";
            }
            else
            {
                fileName = Path.GetFileName(file.FileName);
            }

            var folderPath = Path.Combine(BasePath, folder);
            Directory.CreateDirectory(folderPath);

            var fullPath = Path.Combine(folderPath, fileName);

            using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            return (fileName, fullPath);
        }
        public bool DeleteFile(string folder, string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return false;

            var path = Path.Combine(BasePath, folder, fileName);

            if (!File.Exists(path))
                return false;

            File.Delete(path);
            return true;
        }

        public async Task<byte[]> GetFile(string folder, string fileName)
        {
            var path = Path.Combine(BasePath, folder, fileName);

            if (!File.Exists(path))
                throw new FileNotFoundException("File not found.");

            return await File.ReadAllBytesAsync(path);
        }

        public string GetFullPath(string folder, string fileName)
        {
            return Path.Combine(BasePath, folder, fileName);
        }
    }
}
