using AutoMapper;
using Blog.Application.DTOs.Request;
using Blog.Application.DTOs.Response;
using Blog.Application.Interfaces;
using Blog.Domain.Entities;
using Blog.Domain.Interfaces;

namespace Blog.Application.Services;

public class CommentService : ICommentService
{
    private readonly ICommentRepository _commentRepository;
    private readonly IPostRepository _postRepository;
    private readonly IMapper _mapper;

    public CommentService(ICommentRepository commentRepository,
                         IPostRepository postRepository,
                         IMapper mapper)
    {
        _commentRepository = commentRepository;
        _postRepository = postRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CommentResponseDto>> GetCommentsByPostIdAsync(int postId)
    {
        var comments = await _commentRepository.GetByPostIdAsync(postId);
        return _mapper.Map<IEnumerable<CommentResponseDto>>(comments);
    }

    public async Task<IEnumerable<CommentResponseDto>> GetCommentsByUserIdAsync(int userId)
    {
        var comments = await _commentRepository.GetByUserIdAsync(userId);
        return _mapper.Map<IEnumerable<CommentResponseDto>>(comments);
    }

    public async Task<CommentResponseDto?> GetCommentByIdAsync(int id)
    {
        var comment = await _commentRepository.GetByIdAsync(id);
        return comment == null ? null : _mapper.Map<CommentResponseDto>(comment);
    }

    public async Task<CommentResponseDto> CreateCommentAsync(CommentCreateDto commentCreateDto, int authorId)
    {
        
        var post = await _postRepository.GetByIdAsync(commentCreateDto.PostId);
        if (post == null)
            throw new ArgumentException("Post not found");

        var comment = _mapper.Map<Comment>(commentCreateDto);
        comment.AuthorId = authorId;
        comment.CreatedAt = DateTime.UtcNow;

        await _commentRepository.AddAsync(comment);
        await _commentRepository.SaveChangesAsync();

        return _mapper.Map<CommentResponseDto>(comment);
    }

    public async Task<bool> DeleteCommentAsync(int commentId, int userId)
    {
        var comment = await _commentRepository.GetByIdAsync(commentId);
        if (comment == null)
            return false;

        
        if (comment.AuthorId != userId)
            return false;

        _commentRepository.Delete(comment);
        return await _commentRepository.SaveChangesAsync();
    }
}