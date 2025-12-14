using Mini_Facebook.Domain.Entities;

namespace Mini_Facebook.Domain.Interfaces
{
    public interface IPostLikeRepository
    {
        Task<PostLike?> GetLikeAsync(int userId, int postId);
        Task AddAsync(PostLike like);
        Task RemoveAsync(PostLike like);
        Task SaveChangesAsync();
        Task<List<PostLike>> GetLikesAsync(int postId);
    }
}
