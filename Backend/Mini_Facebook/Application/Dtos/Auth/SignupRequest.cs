namespace Mini_Facebook.Application.Dtos.Auth
{
    public class SignupRequest
    {
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string DisplayName { get; set; } = null!;
        public string? Bio { get; set; }
    }
}
