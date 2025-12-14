namespace Mini_Facebook.Application.Dtos.Posts
{
    public class CreatePostRequest
    {
        public string? Text { get; set; }
        public IFormFile? Media { get; set; }
    }
}
