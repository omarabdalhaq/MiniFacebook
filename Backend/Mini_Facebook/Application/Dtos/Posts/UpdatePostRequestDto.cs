namespace Mini_Facebook.Application.Dtos.Posts
{
    public class UpdatePostRequestDto
    {
        public string Text { get; set; } = string.Empty;
        public IFormFile? Media { get; set; }
    }
}
