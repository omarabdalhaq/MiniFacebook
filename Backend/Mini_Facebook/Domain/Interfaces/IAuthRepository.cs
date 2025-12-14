using Mini_Facebook.Domain.Entities;

namespace Mini_Facebook.Domain.Interfaces
{
    public interface IAuthRepository
    {
        Task<User?> GetUserByEmailAsync(string email);
        Task<bool> EmailExistsAsync(string email);
        Task AddUserAsync(User user);
        Task AddRefreshTokenAsync(RefreshToken token);
        Task<RefreshToken?> GetRefreshTokenAsync(string token);
        Task SaveChangesAsync();
    }
}
