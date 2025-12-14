using Mini_Facebook.Application.Dtos.Auth;

namespace Mini_Facebook.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponse> SignupAsync(SignupRequest request);
        Task<AuthResponse> LoginAsync(LoginRequest request);
        Task<AuthResponse> RefreshAsync(string? refreshToken);


    }
}
