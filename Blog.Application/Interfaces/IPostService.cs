using Blog.Application.DTOs.Request;
using Blog.Application.DTOs.Response;

namespace Blog.Application.Interfaces;

public interface IPostService
{
    Task<IEnumerable<PostResponseDto>> GetAllPostsAsync();
    Task<IEnumerable<PostResponseDto>> GetPublicPostsByUserIdAsync(int userId);
    Task<IEnumerable<PostResponseDto>> GetAllPostsByUserIdAsync(int userId);
    Task<PostResponseDto?> GetPostByIdAsync(int id);
    Task<PostResponseDto> CreatePostAsync(PostCreateDto postCreateDto, int authorId);
    Task<bool> DeletePostAsync(int postId, int userId);
    Task<PostResponseDto?> UpdatePostAsync(int postId, PostUpdateDto postUpdateDto, int userId);

}