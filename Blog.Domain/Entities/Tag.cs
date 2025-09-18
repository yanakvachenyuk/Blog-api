using System.ComponentModel.DataAnnotations;

namespace Blog.Domain.Entities;

public class Tag
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    public List<Post> Posts { get; set; } = new();
}