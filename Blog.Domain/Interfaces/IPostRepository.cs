using Blog.Domain.Entities;

namespace Blog.Domain.Interfaces;

public interface IPostRepository
{
    Task<Post?> GetByIdAsync(int id);
    Task<IEnumerable<Post>> GetAllAsync(); 
    Task<IEnumerable<Post>> GetPublicPostsByUserIdAsync(int userId); 
    Task<IEnumerable<Post>> GetAllPostsByUserIdAsync(int userId);
    Task AddAsync(Post post);
    void Update(Post post);
    void Delete(Post post);
    Task<bool> SaveChangesAsync();
}