using Blog.Domain.Entities;
using Blog.Domain.Interfaces;
using Blog.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Blog.Infrastructure.Repositories;

public class PostRepository : RepositoryBase<Post>, IPostRepository
{
    public PostRepository(ApplicationDbContext context) : base(context)
    {
    }

    public override async Task<IEnumerable<Post>> GetAllAsync() =>
    await _context.Posts
        .Where(p => p.IsPublic) 
        .Include(p => p.Tags)
        .Include(p => p.Author)
        .ToListAsync();

    public async Task<IEnumerable<Post>> GetPublicPostsByUserIdAsync(int userId) =>
        await _context.Posts
            .Where(p => p.AuthorId == userId && p.IsPublic) 
            .Include(p => p.Tags)
            .Include(p => p.Author)
            .ToListAsync();

    public async Task<IEnumerable<Post>> GetAllPostsByUserIdAsync(int userId) =>
        await _context.Posts
            .Where(p => p.AuthorId == userId) 
            .Include(p => p.Tags)
            .Include(p => p.Author)
            .ToListAsync();

    public override async Task<Post?> GetByIdAsync(int id) =>
        await _context.Posts
            .Include(p => p.Tags)
            .Include(p => p.Author) 
            .FirstOrDefaultAsync(p => p.Id == id);
}