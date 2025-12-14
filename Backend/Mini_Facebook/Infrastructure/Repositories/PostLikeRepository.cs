using Microsoft.EntityFrameworkCore;
using Mini_Facebook.Domain.Entities;
using Mini_Facebook.Domain.Interfaces;
using Mini_Facebook.Infrastructure.Data;

namespace Mini_Facebook.Infrastructure.Repositories
{
    public class PostLikeRepository : IPostLikeRepository
    {
        private readonly AppDbContext _db;

        public PostLikeRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<PostLike?> GetLikeAsync(int userId, int postId)
            => await _db.PostLikes.FirstOrDefaultAsync(l => l.UserId == userId && l.PostId == postId);

        public async Task AddAsync(PostLike like)
            => await _db.PostLikes.AddAsync(like);

        public Task RemoveAsync(PostLike like)
        {
            _db.PostLikes.Remove(like);
            return Task.CompletedTask;
        }

        public async Task<List<PostLike>> GetLikesAsync(int postId)
            => await _db.PostLikes.Include(l => l.User).Where(l => l.PostId == postId).ToListAsync();

        public async Task SaveChangesAsync()
            => await _db.SaveChangesAsync();
    }
}
