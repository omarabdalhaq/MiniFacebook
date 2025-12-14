using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Mini_Facebook.Application.Interfaces;
using Mini_Facebook.Application.Dtos.Posts;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PostsController : ControllerBase
{
    private readonly IPostService _posts;
    private readonly IFileStorageService _storage;

    public PostsController(IPostService posts, IFileStorageService storage)
    {
        _posts = posts;
        _storage = storage;
    }

    [HttpGet("feed")]
    public async Task<IActionResult> GetFeed(int page = 1, int pageSize = 10)
    {
        int currentUser = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var (items, total) = await _posts.GetFeedAsync(currentUser, page, pageSize);
        return Ok(new { items, total });
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetUserPosts(int userId)
    {
        int currentUser = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var posts = await _posts.GetPostsByUserAsync(currentUser, userId);
        return Ok(posts.Select(p => new {
            p.Id,
            p.Text,
            p.MediaUrl,
            p.CreatedAt,
            AuthorId = p.UserId,
            p.AuthorName,
            p.LikesCount,
            p.LikedByCurrentUser
        }));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePost(
    int id,
    [FromForm] UpdatePostRequestDto request)
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var updated = await _posts.UpdatePostAsync(
            userId,
            id,
            request.Text,
            request.Media
        );

        return updated
            ? Ok(new { message = "Post updated" })
            : BadRequest(new { message = "You cannot edit this post" });
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePost(int id)
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var deleted = await _posts.DeletePostAsync(userId, id);

        return deleted
            ? Ok(new { message = "Post Deleted" })
            : BadRequest(new { message = "You cannot delete this post" });
    }

    [HttpPost]
    public async Task<IActionResult> CreatePost([FromForm] CreatePostRequest request)
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        string? fileName = null;
        if (request.Media != null)
            fileName = await _storage.SaveAsync(request.Media);

        var post = await _posts.CreatePostAsync(userId, request.Text, fileName);
        return Ok(post);
    }

    [HttpPost("{id}/like")]
    public async Task<IActionResult> Like(int id)
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _posts.LikeAsync(userId, id);
        return NoContent();
    }

    [HttpDelete("{id}/like")]
    public async Task<IActionResult> Unlike(int id)
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _posts.UnlikeAsync(userId, id);
        return NoContent();
    }

    [HttpGet("{postId}/liked")]
    public async Task<IActionResult> IsLiked(int postId)
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var liked = await _posts.IsLikedAsync(userId, postId);
        return Ok(new { liked });
    }

    [HttpGet("{postId}/likes")]
    public async Task<IActionResult> GetLikes(int postId)
    {
        var likes = await _posts.GetLikesAsync(postId);
        return Ok(likes);
    }

}
