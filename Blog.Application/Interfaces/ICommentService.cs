using Blog.Application.DTOs.Request;
using Blog.Application.DTOs.Response;

namespace Blog.Application.Interfaces;

public interface ICommentService
{
    Task<IEnumerable<CommentResponseDto>> GetCommentsByPostIdAsync(int postId);
    Task<IEnumerable<CommentResponseDto>> GetCommentsByUserIdAsync(int userId);
    Task<CommentResponseDto?> GetCommentByIdAsync(int id);
    Task<CommentResponseDto> CreateCommentAsync(CommentCreateDto commentCreateDto, int authorId);
    Task<bool> DeleteCommentAsync(int commentId, int userId);
}