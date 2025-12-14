using Mini_Facebook.Domain.Entities;
using Mini_Facebook.Domain.Interfaces;
using Mini_Facebook.Application.Interfaces;
using Mini_Facebook.Application.Dtos.Auth;
using Mini_Facebook.Infrastructure.Repositories;

namespace Mini_Facebook.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _repo;
        private readonly IJwtTokenGenerator _jwt;

        public AuthService(IAuthRepository repo, IJwtTokenGenerator jwt)
        {
            _repo = repo;
            _jwt = jwt;
        }

        public async Task<AuthResponse> SignupAsync(SignupRequest request)
        {
            if (await _repo.EmailExistsAsync(request.Email))
                throw new ArgumentException("Email already exists");
            if(string.IsNullOrEmpty(request.Bio))
            {
                request.Bio = string.Empty;
            }
            var user = new User
            {
                UserName = request.UserName,
                DisplayName = request.DisplayName,
                Email = request.Email,
                Bio = request.Bio,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
            };

            await _repo.AddUserAsync(user);

            var token = GenerateTokens(user);
            return token;
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            var user = await _repo.GetUserByEmailAsync(request.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                throw new ArgumentException("Invalid email or password");

            return GenerateTokens(user);
        }

        public async Task<AuthResponse> RefreshAsync(string? refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                throw new UnauthorizedAccessException("Refresh token not received");

            var tokenDb = await _repo.GetRefreshTokenAsync(refreshToken)
                          ?? throw new UnauthorizedAccessException("Invalid refresh token");

            if (tokenDb.ExpiresAt < DateTime.UtcNow)
                throw new UnauthorizedAccessException("Refresh Token Expired");

            tokenDb.IsRevoked = true;
            await _repo.SaveChangesAsync();

            return GenerateTokens(tokenDb.User);
        }


        private AuthResponse GenerateTokens(User user)
        {
            var access = _jwt.GenerateAccessToken(user, out DateTime expiresAt);

            var refresh = new RefreshToken
            {
                UserId = user.Id,
                Token = Guid.NewGuid().ToString(),
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            };

            _ = _repo.AddRefreshTokenAsync(refresh);

            return new AuthResponse
            {
                AccessToken = access,
                RefreshToken = refresh.Token,
                ExpiresAt = expiresAt,
                UserId = user.Id,
                UserName = user.UserName,
                DisplayName = user.DisplayName
            };
        }
    }
}
