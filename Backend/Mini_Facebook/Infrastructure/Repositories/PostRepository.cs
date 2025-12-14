using Microsoft.EntityFrameworkCore;
using Mini_Facebook.Domain.Entities;
using Mini_Facebook.Domain.Interfaces;
using Mini_Facebook.Infrastructure.Data;

namespace Mini_Facebook.Infrastructure.Repositories
{
    public class PostRepository : IPostRepository
    {
        private readonly AppDbContext _db;

        public PostRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Post?> GetByIdAsync(int id)
        => await _db.Posts
            .Include(p => p.Author)
            .Include(p => p.Likes)
            .FirstOrDefaultAsync(p => p.Id == id);


        public async Task AddAsync(Post post)
            => await _db.Posts.AddAsync(post);

        public async Task DeleteAsync(Post post)
            => _db.Posts.Remove(post);

        public async Task<List<Post>> GetPostsByUserAsync(int userId)
        => await _db.Posts
            .Include(p => p.Author)
            .Include(p => p.Likes)
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();


        public async Task<(List<Post>, int)> GetFeedAsync(int page, int pageSize)
        {
            var query = _db.Posts
                .Include(p => p.Author)
                .Include(p => p.Likes)
                .OrderByDescending(p => p.CreatedAt);

            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            var total = await query.CountAsync();

            return (items, total);
        }

        public async Task<bool> IsLikedAsync(int userId, int postId)
            => await _db.PostLikes.AnyAsync(l => l.UserId == userId && l.PostId == postId);

        public async Task AddLikeAsync(PostLike like)
            => await _db.PostLikes.AddAsync(like);

        public Task RemoveLikeAsync(PostLike like)
        {
            _db.PostLikes.Remove(like);
            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
            => await _db.SaveChangesAsync();
    }
}
