namespace Mini_Facebook.Domain.Entities
{
    public class Post
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User Author { get; set; } = null!;
        public string? Text { get; set; }
        public string? MediaPath { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<PostLike> Likes { get; set; } = new List<PostLike>();
    }
}
