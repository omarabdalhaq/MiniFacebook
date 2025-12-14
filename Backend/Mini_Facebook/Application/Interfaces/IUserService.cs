using Mini_Facebook.Application.Dtos.Users;

namespace Mini_Facebook.Application.Interfaces
{
    public interface IUserService
    {
        Task<UserProfileDto?> GetProfileAsync(int viewerId, int profileUserId, int page, int pageSize);
        Task UpdateProfileAsync(int userId, UpdateProfileDto dto);
        Task<string?> UpdateProfileImageAsync(int userId, IFormFile file);
        Task<string?> UpdateCoverImageAsync(int userId, IFormFile file);
    }
}
