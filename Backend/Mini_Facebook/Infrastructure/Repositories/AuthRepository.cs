using Microsoft.EntityFrameworkCore;
using Mini_Facebook.Domain.Entities;
using Mini_Facebook.Domain.Interfaces;
using Mini_Facebook.Infrastructure.Data;

namespace Mini_Facebook.Infrastructure.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly AppDbContext _db;

        public AuthRepository(AppDbContext db)
        {
            _db = db;
        }

        public Task<User?> GetUserByEmailAsync(string email)
            => _db.Users.FirstOrDefaultAsync(u => u.Email == email);

        public Task<bool> EmailExistsAsync(string email)
            => _db.Users.AnyAsync(u => u.Email == email);

        public async Task AddUserAsync(User user)
        {
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
        }

        public async Task AddRefreshTokenAsync(RefreshToken token)
        {
            _db.RefreshTokens.Add(token);
            await _db.SaveChangesAsync();
        }

        public Task<RefreshToken?> GetRefreshTokenAsync(string token)
            => _db.RefreshTokens.Include(t => t.User)
                                .FirstOrDefaultAsync(r => r.Token == token && !r.IsRevoked);

        public Task SaveChangesAsync()
            => _db.SaveChangesAsync();
    }
}
