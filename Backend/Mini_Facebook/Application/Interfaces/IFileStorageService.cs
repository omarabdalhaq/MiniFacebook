namespace Mini_Facebook.Application.Interfaces
{
    public interface IFileStorageService
    {
        Task<string?> SaveAsync(IFormFile file);
        string GetUrl(string fileName);
    }
}
