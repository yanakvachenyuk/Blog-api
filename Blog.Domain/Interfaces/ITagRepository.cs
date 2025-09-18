using Blog.Domain.Entities;

namespace Blog.Domain.Interfaces;

public interface ITagRepository
{
    Task<Tag?> GetByIdAsync(int id);
    Task<Tag?> GetByNameAsync(string name);
    Task<IEnumerable<Tag>> GetAllAsync();
    Task AddAsync(Tag tag);
    void Update(Tag tag);
    void Delete(Tag tag);
    Task<bool> SaveChangesAsync();
}