using Mini_Facebook.Domain.Entities;

namespace Mini_Facebook.Domain.Interfaces
{
    public interface IPostRepository
    {
        Task<Post?> GetByIdAsync(int id);
        Task AddAsync(Post post);
        Task DeleteAsync(Post post);
        Task<List<Post>> GetPostsByUserAsync(int userId);
        Task<(List<Post>, int)> GetFeedAsync(int page, int pageSize);
        Task<bool> IsLikedAsync(int userId, int postId);
        Task AddLikeAsync(PostLike like);
        Task RemoveLikeAsync(PostLike like);
        Task SaveChangesAsync();
    }
}
