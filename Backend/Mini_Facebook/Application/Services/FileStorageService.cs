using Mini_Facebook.Application.Interfaces;

namespace Mini_Facebook.Application.Services
{
    public class FileStorageService : IFileStorageService
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;

        public FileStorageService(IWebHostEnvironment env, IConfiguration config)
        {
            _env = env;
            _config = config;
        }

        public async Task<string> SaveAsync(IFormFile file)
        {
            string folder = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(folder);

            string fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            string fullPath = Path.Combine(folder, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
                await file.CopyToAsync(stream);

            return fileName;
        }

        public string GetUrl(string fileName)
        {
            string baseUrl = _config["AppBaseUrl"] ?? "";
            return $"{baseUrl}/uploads/{fileName}";
        }
    }
}
