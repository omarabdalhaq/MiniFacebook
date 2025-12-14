using Mini_Facebook.Application.Interfaces;
using Mini_Facebook.Application.Dtos.Posts;
using Mini_Facebook.Domain.Entities;
using Mini_Facebook.Domain.Interfaces;

namespace Mini_Facebook.Application.Services
{
    public class PostService : IPostService
    {
        private readonly IPostRepository _posts;
        private readonly IPostLikeRepository _likes;
        private readonly IUserRepository _users;
        private readonly IFileStorageService _storage;

        public PostService(IPostRepository posts, IPostLikeRepository likes, IUserRepository users, IFileStorageService storage)
        {
            _posts = posts;
            _likes = likes;
            _users = users;
            _storage = storage;
        }

        public async Task<(List<PostDto>, int)> GetFeedAsync(int userId, int page, int pageSize)
        {
            var (items, total) = await _posts.GetFeedAsync(page, pageSize);

            var result = items.Select(p => new PostDto
            {
                Id = p.Id,
                UserId = p.UserId,
                AuthorName = p.Author.DisplayName ?? p.Author.UserName,
                AuthorImage= p.Author.ProfileImage != null ? _storage.GetUrl(p.Author.ProfileImage) : null, 
                Text = p.Text,
                MediaUrl = p.MediaPath != null ? _storage.GetUrl(p.MediaPath) : null,
                CreatedAt = p.CreatedAt,
                LikesCount = p.Likes.Count,
                LikedByCurrentUser = p.Likes.Any(l => l.UserId == userId)
            }).ToList();

            return (result, total);
        }

        public async Task<PostDto> CreatePostAsync(int userId, string? text, string? mediaFileName)
        {
            var post = new Post
            {
                UserId = userId,
                Text = text,
                MediaPath = mediaFileName
            };

            await _posts.AddAsync(post);
            await _posts.SaveChangesAsync();

            var user = await _users.GetByIdAsync(userId);

            return new PostDto
            {
                Id = post.Id,
                AuthorName = user!.DisplayName,
                AuthorImage= user.ProfileImage,
                Text = post.Text,
                MediaUrl = mediaFileName != null ? _storage.GetUrl(mediaFileName) : null,
                LikesCount = 0,
                LikedByCurrentUser = false,
                CreatedAt = post.CreatedAt
            };
        }

        public async Task<List<PostDto>> GetPostsByUserAsync(int currentUserId, int userId)
        {
            var posts = await _posts.GetPostsByUserAsync(userId);

            return posts.Select(p => new PostDto
            {
                Id = p.Id,
                UserId = p.UserId,
                AuthorName = p.Author.DisplayName,
                Text = p.Text,
                MediaUrl = p.MediaPath != null ? _storage.GetUrl(p.MediaPath) : null,
                CreatedAt = p.CreatedAt,
                LikesCount = p.Likes.Count,
                LikedByCurrentUser = p.Likes.Any(l => l.UserId == currentUserId)
            }).ToList();
        }

        public async Task<bool> UpdatePostAsync(int userId, int postId, string? newText, IFormFile? media)
        {
            var post = await _posts.GetByIdAsync(postId);
            if (post == null || post.UserId != userId)
                return false;

            if (!string.IsNullOrWhiteSpace(newText))
                post.Text = newText;

            if (media != null)
            {
                var fileName = await _storage.SaveAsync(media);
                post.MediaPath = fileName;
            }

            await _posts.SaveChangesAsync();
            return true;
        }


        public async Task<bool> DeletePostAsync(int userId, int postId)
        {
            var post = await _posts.GetByIdAsync(postId);
            if (post == null || post.UserId != userId)
                return false;

            await _posts.DeleteAsync(post);
            await _posts.SaveChangesAsync();
            return true;
        }

        public async Task LikeAsync(int userId, int postId)
        {
            var exists = await _likes.GetLikeAsync(userId, postId);
            if (exists != null) return;

            await _likes.AddAsync(new PostLike { UserId = userId, PostId = postId });
            await _likes.SaveChangesAsync();
        }

        public async Task UnlikeAsync(int userId, int postId)
        {
            var like = await _likes.GetLikeAsync(userId, postId);
            if (like == null) return;

            await _likes.RemoveAsync(like);
            await _likes.SaveChangesAsync();
        }

        public async Task<bool> IsLikedAsync(int userId, int postId)
            => await _posts.IsLikedAsync(userId, postId);

        public async Task<IEnumerable<object>> GetLikesAsync(int postId)
        {
            var likes = await _likes.GetLikesAsync(postId);

            return likes.Select(l => new
            {
                l.UserId,
                l.User.UserName,
                l.User.DisplayName
            });
        }
    }
}
