using Blog.Application.DTOs.Request;
using Blog.Application.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization; 
using System.Security.Claims; 

namespace Blog.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] 
public class PostsController : ControllerBase
{
    private readonly IPostService _postService;
    private readonly ILogger<PostsController> _logger;
    private readonly IValidator<PostCreateDto> _validator;

    public PostsController(IPostService postService,
                          ILogger<PostsController> logger,
                          IValidator<PostCreateDto> validator)
    {
        _postService = postService;
        _logger = logger;
        _validator = validator;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAllPosts()
    {
        try
        {
            var posts = await _postService.GetAllPostsAsync(); 
            return Ok(posts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all posts");
            return StatusCode(500, "Internal server error");
        }
    }

    
    [HttpGet("user/{userId}/public")]
    [AllowAnonymous]
    public async Task<IActionResult> GetUserPublicPosts(int userId)
    {
        try
        {
            var posts = await _postService.GetPublicPostsByUserIdAsync(userId);
            return Ok(posts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user public posts for user: {UserId}", userId);
            return StatusCode(500, "Internal server error");
        }
    }

    
    [HttpGet("user/my-posts")]
    [Authorize]
    public async Task<IActionResult> GetMyPosts()
    {
        try
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var posts = await _postService.GetAllPostsByUserIdAsync(currentUserId); 
            return Ok(posts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user posts");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    [AllowAnonymous] 
    public async Task<IActionResult> GetPostById(int id)
    {
        try
        {
            var post = await _postService.GetPostByIdAsync(id);
            if (post == null)
                return NotFound();

            return Ok(post);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting post by ID: {PostId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreatePost([FromBody] PostCreateDto postCreateDto)
    {
        try
        {
            var validationResult = await _validator.ValidateAsync(postCreateDto);
            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors);

           
            var authorId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var createdPost = await _postService.CreatePostAsync(postCreateDto, authorId);
            return CreatedAtAction(nameof(GetPostById), new { id = createdPost.Id }, createdPost);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating post");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePost(int id)
    {
        try
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var result = await _postService.DeletePostAsync(id, userId);

            if (!result)
                return NotFound();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting post: {PostId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePost(int id, [FromBody] PostUpdateDto postUpdateDto)
    {
        try
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var updatedPost = await _postService.UpdatePostAsync(id, postUpdateDto, userId);

            if (updatedPost == null)
                return NotFound();

            return Ok(updatedPost);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating post: {PostId}", id);
            return StatusCode(500, "Internal server error");
        }
    }
}