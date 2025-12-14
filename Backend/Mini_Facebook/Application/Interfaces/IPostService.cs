using Mini_Facebook.Application.Dtos.Posts;

namespace Mini_Facebook.Application.Interfaces
{
    public interface IPostService
    {
        Task<(List<PostDto> Items, int Total)> GetFeedAsync(int currentUserId, int page, int pageSize);
        Task<PostDto> CreatePostAsync(int userId, string? text, string? mediaName);
        Task LikeAsync(int userId, int postId);
        Task UnlikeAsync(int userId, int postId);
        Task<bool> IsLikedAsync(int userId, int postId);
        Task<bool> DeletePostAsync(int userId, int postId);
        Task<IEnumerable<object>> GetLikesAsync(int postId);
        Task<List<PostDto>> GetPostsByUserAsync(int currentUserId, int userId);
        Task<bool> UpdatePostAsync(int userId, int postId, string newText, IFormFile? media);

    }
}
