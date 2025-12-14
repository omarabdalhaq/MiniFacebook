using Mini_Facebook.Domain.Entities;

namespace Mini_Facebook.Application.Interfaces
{
    public interface IJwtTokenGenerator
    {
        string GenerateAccessToken(User user, out DateTime expiresAt);
    }
}
