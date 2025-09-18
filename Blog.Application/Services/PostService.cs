using AutoMapper;
using Blog.Application.DTOs.Request;
using Blog.Application.DTOs.Response;
using Blog.Application.Interfaces;
using Blog.Domain.Entities;
using Blog.Domain.Interfaces;

namespace Blog.Application.Services;

public class PostService : IPostService
{
    private readonly IPostRepository _postRepository;
    private readonly IUserRepository _userRepository;
    private readonly ITagRepository _tagRepository;
    private readonly IMapper _mapper;

    public PostService(IPostRepository postRepository,
                      IUserRepository userRepository,
                      ITagRepository tagRepository,
                      IMapper mapper)
    {
        _postRepository = postRepository;
        _userRepository = userRepository;
        _tagRepository = tagRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PostResponseDto>> GetAllPostsAsync()
    {
        var posts = await _postRepository.GetAllAsync(); 
        return _mapper.Map<IEnumerable<PostResponseDto>>(posts);
    }

   
    public async Task<IEnumerable<PostResponseDto>> GetPublicPostsByUserIdAsync(int userId)
    {
        var posts = await _postRepository.GetPublicPostsByUserIdAsync(userId);
        return _mapper.Map<IEnumerable<PostResponseDto>>(posts);
    }

    public async Task<IEnumerable<PostResponseDto>> GetAllPostsByUserIdAsync(int userId)
    {
        var posts = await _postRepository.GetAllPostsByUserIdAsync(userId);
        return _mapper.Map<IEnumerable<PostResponseDto>>(posts);
    }

    
    public async Task<PostResponseDto?> GetPostByIdAsync(int id)
    {
        var post = await _postRepository.GetByIdAsync(id);
        return post == null ? null : _mapper.Map<PostResponseDto>(post);
    }

    public async Task<PostResponseDto> CreatePostAsync(PostCreateDto postCreateDto, int authorId)
    {
        var author = await _userRepository.GetByIdAsync(authorId);
        if (author == null)
            throw new ArgumentException("Author not found");

        var post = _mapper.Map<Post>(postCreateDto);
        post.AuthorId = authorId;
        post.CreatedAt = DateTime.UtcNow;

        if (postCreateDto.Tags != null && postCreateDto.Tags.Any())
        {
            foreach (var tagName in postCreateDto.Tags)
            {
                var normalizedTagName = tagName.Trim().ToLower();
                var tag = await _tagRepository.GetByNameAsync(normalizedTagName);

                if (tag == null)
                {
                    tag = new Tag { Name = normalizedTagName };
                    await _tagRepository.AddAsync(tag);
                }

                post.Tags.Add(tag);
            }
        }

        await _postRepository.AddAsync(post);
        await _postRepository.SaveChangesAsync();

        return _mapper.Map<PostResponseDto>(post);
    }

    public async Task<bool> DeletePostAsync(int postId, int userId)
    {
        var post = await _postRepository.GetByIdAsync(postId);
        if (post == null)
            return false;

        if (post.AuthorId != userId)
            return false;

        _postRepository.Delete(post);
        return await _postRepository.SaveChangesAsync();
    }

    public async Task<PostResponseDto?> UpdatePostAsync(int postId, PostUpdateDto postUpdateDto, int userId)
    {
        var post = await _postRepository.GetByIdAsync(postId);
        if (post == null)
            return null;

        if (post.AuthorId != userId)
            return null;

        post.Title = postUpdateDto.Title;
        post.Content = postUpdateDto.Content;
        post.IsPublic = postUpdateDto.IsPublic;
        post.UpdatedAt = DateTime.UtcNow;

        
        post.Tags.Clear();
        if (postUpdateDto.Tags != null && postUpdateDto.Tags.Any())
        {
            foreach (var tagName in postUpdateDto.Tags)
            {
                var normalizedTagName = tagName.Trim().ToLower();
                var tag = await _tagRepository.GetByNameAsync(normalizedTagName);

                if (tag == null)
                {
                    tag = new Tag { Name = normalizedTagName };
                    await _tagRepository.AddAsync(tag);
                }

                post.Tags.Add(tag);
            }
        }

        _postRepository.Update(post);
        await _postRepository.SaveChangesAsync();

        return _mapper.Map<PostResponseDto>(post);
    }

}