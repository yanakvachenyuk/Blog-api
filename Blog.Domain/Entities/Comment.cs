using System.ComponentModel.DataAnnotations;

namespace Blog.Domain.Entities;

public class Comment
{
    public int Id { get; set; }

    [Required]
    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public int AuthorId { get; set; }
    public User Author { get; set; } = null!;

    public int PostId { get; set; }
    public Post Post { get; set; } = null!;
}