using Blog.Application.DTOs.Request;
using Blog.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Blog.API.Controllers;

[ApiController]
[Route("api/posts/{postId}/comments")]
[Authorize]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _commentService;
    private readonly ILogger<CommentsController> _logger;

    public CommentsController(ICommentService commentService, ILogger<CommentsController> logger)
    {
        _commentService = commentService;
        _logger = logger;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetComments(int postId)
    {
        try
        {
            var comments = await _commentService.GetCommentsByPostIdAsync(postId);
            return Ok(comments);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting comments for post: {PostId}", postId);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreateComment(int postId, [FromBody] CommentCreateDto commentCreateDto)
    {
        try
        {
             
            if (commentCreateDto.PostId != postId)
                return BadRequest("Post ID mismatch");

            var authorId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var createdComment = await _commentService.CreateCommentAsync(commentCreateDto, authorId);

            return CreatedAtAction(nameof(GetComments), new { postId = postId }, createdComment);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating comment for post: {PostId}", postId);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpDelete("{commentId}")]
    public async Task<IActionResult> DeleteComment(int postId, int commentId)
    {
        try
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var result = await _commentService.DeleteCommentAsync(commentId, userId);

            if (!result)
                return NotFound();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting comment: {CommentId}", commentId);
            return StatusCode(500, "Internal server error");
        }
    }
}