using System.ComponentModel.DataAnnotations;

namespace Blog.Application.DTOs.Request;

public class PostUpdateDto
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    public bool IsPublic { get; set; } = true;
    public List<string> Tags { get; set; } = new();
}