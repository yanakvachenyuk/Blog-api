using Blog.Domain.Entities;

namespace Blog.Domain.Interfaces;

public interface ICommentRepository
{
    Task<Comment?> GetByIdAsync(int id);
    Task<IEnumerable<Comment>> GetByPostIdAsync(int postId);
    Task<IEnumerable<Comment>> GetByUserIdAsync(int userId);
    Task AddAsync(Comment comment);
    void Update(Comment comment);
    void Delete(Comment comment);
    Task<bool> SaveChangesAsync();
}