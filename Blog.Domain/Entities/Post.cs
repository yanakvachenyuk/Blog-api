using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace Blog.Domain.Entities;

public class Post
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsPublic { get; set; } = true;

    
    public int AuthorId { get; set; }
    public User Author { get; set; } = null!;


    public List<Comment> Comments { get; set; } = new();

    
    public List<Tag> Tags { get; set; } = new();
}