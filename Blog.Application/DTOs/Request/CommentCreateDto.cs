using System.ComponentModel.DataAnnotations;

namespace Blog.Application.DTOs.Request;

public class CommentCreateDto
{
    [Required]
    [MinLength(1)]
    [MaxLength(1000)]
    public string Content { get; set; } = string.Empty;

    [Required]
    public int PostId { get; set; }
}