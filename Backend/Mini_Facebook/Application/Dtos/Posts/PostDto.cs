namespace Mini_Facebook.Application.Dtos.Posts
{
    public class PostDto
    {
        public int Id { get; set; }
        public string AuthorName { get; set; } = null!;
        public string? AuthorImage { get; set; }
        public string? Text { get; set; }
        public string? MediaUrl { get; set; }
        public int LikesCount { get; set; }
        public bool LikedByCurrentUser { get; set; }
        public DateTime CreatedAt { get; set; }
        public int UserId { get; set; }
    }
}
