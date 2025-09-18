using System.ComponentModel.DataAnnotations;

namespace Blog.Application.DTOs.Request;

public class RefreshTokenRequestDto
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}