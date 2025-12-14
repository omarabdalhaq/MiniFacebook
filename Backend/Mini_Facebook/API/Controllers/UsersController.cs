using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Mini_Facebook.Application.Interfaces;
using Mini_Facebook.Application.Dtos.Users;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _users;

    public UsersController(IUserService users)
    {
        _users = users;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProfile(int id, int page = 1, int pageSize = 10)
    {
        int viewerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var profile = await _users.GetProfileAsync(viewerId, id, page, pageSize);
        if (profile == null) return NotFound();

        return Ok(profile);
    }

    [HttpPut("update")]
    public async Task<IActionResult> UpdateProfile([FromForm] UpdateProfileDto dto)
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _users.UpdateProfileAsync(userId, dto);
        return Ok(new { message = "Profile updated" });
    }

    [HttpPost("upload-profile-image")]
    public async Task<IActionResult> UploadProfileImage([FromForm] UploadImageRequest request)
    {
        if (request.Image == null || request.Image.Length == 0)
            return BadRequest("No file selected");

        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var fileName = await _users.UpdateProfileImageAsync(userId, request.Image);

        return Ok(new { imageUrl = fileName });
    }


    [HttpPost("upload-cover-image")]
    public async Task<IActionResult> UploadCoverImage([FromForm] UploadImageRequest request)
    {
        if (request.Image == null || request.Image.Length == 0)
            return BadRequest("No file selected");

        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var url = await _users.UpdateCoverImageAsync(userId, request.Image);

        return Ok(new { imageUrl = url });
    }
}
