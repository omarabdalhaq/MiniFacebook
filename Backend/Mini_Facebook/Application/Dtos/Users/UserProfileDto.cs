using Mini_Facebook.Application.Dtos.Posts;

namespace Mini_Facebook.Application.Dtos.Users
{
    public class UserProfileDto
    {
        public int Id { get; set; }
        public string UserName { get; set; } = null!;
        public string DisplayName { get; set; } = null!;
        public string? Bio { get; set; }

        public string? ProfileImageUrl { get; set; }
        public string? CoverImageUrl { get; set; }

        public int PostsCount => Posts.Count();

        public IEnumerable<PostDto> Posts { get; set; } = new List<PostDto>();
    }
}
