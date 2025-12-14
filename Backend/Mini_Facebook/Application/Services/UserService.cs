using Mini_Facebook.Application.Dtos.Posts;
using Mini_Facebook.Application.Dtos.Users;
using Mini_Facebook.Application.Interfaces;
using Mini_Facebook.Domain.Interfaces;

namespace Mini_Facebook.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _users;
        private readonly IPostRepository _posts;
        private readonly IFileStorageService _storage;

        public UserService(IUserRepository users, IPostRepository posts, IFileStorageService storage)
        {
            _users = users;
            _posts = posts;
            _storage = storage;
        }

        public async Task<UserProfileDto?> GetProfileAsync(int viewerId, int profileUserId, int page, int pageSize)
        {
            var user = await _users.GetByIdAsync(profileUserId);
            if (user == null) return null;
            var postsDb = await _posts.GetPostsByUserAsync(profileUserId);

            var posts = postsDb
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new PostDto
                {
                    Id = p.Id,
                    UserId = p.UserId,
                    AuthorName = p.Author.DisplayName ?? p.Author.UserName,
                    AuthorImage = p.Author.ProfileImage != null ? _storage.GetUrl(p.Author.ProfileImage) : null,
                    Text = p.Text,
                    MediaUrl = p.MediaPath != null ? _storage.GetUrl(p.MediaPath) : null,
                    LikesCount = p.Likes.Count,
                    LikedByCurrentUser = p.Likes.Any(l => l.UserId == viewerId),
                    CreatedAt = p.CreatedAt
                }).ToList();

            return new UserProfileDto
            {
                Id = user.Id,
                UserName = user.UserName,
                DisplayName = user.DisplayName,
                Bio = user.Bio,
                ProfileImageUrl = user.ProfileImage != null ? _storage.GetUrl(user.ProfileImage) : null,
                CoverImageUrl = user.CoverImage != null ? _storage.GetUrl(user.CoverImage) : null,
                Posts = posts
            };
        }

        public async Task<string?> UpdateProfileImageAsync(int userId, IFormFile file)
        {
            var user = await _users.GetByIdAsync(userId) ?? throw new Exception("User not found");
            var fileName = await _storage.SaveAsync(file);

            user.ProfileImage = fileName!;
            await _users.SaveChangesAsync();
            return _storage.GetUrl(fileName!);
        }

        public async Task<string?> UpdateCoverImageAsync(int userId, IFormFile file)
        {
            var user = await _users.GetByIdAsync(userId) ?? throw new Exception("User not found");
            var fileName = await _storage.SaveAsync(file);

            user.CoverImage = fileName!;
            await _users.SaveChangesAsync();
            return _storage.GetUrl(fileName!);
        }

        public async Task UpdateProfileAsync(int userId, UpdateProfileDto dto)
        {
            var user = await _users.GetByIdAsync(userId);

            user.DisplayName = dto.DisplayName;
            user.Bio = dto.Bio;

            if (dto.ProfileImage != null)
                user.ProfileImage = await _storage.SaveAsync(dto.ProfileImage);

            if (dto.CoverImage != null)
                user.CoverImage = await _storage.SaveAsync(dto.CoverImage);

            await _users.SaveChangesAsync();
        }

    }
}
