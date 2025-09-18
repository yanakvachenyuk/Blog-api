using Blog.Application.DTOs.Request;
using Blog.Application.DTOs.Response;

namespace Blog.Application.Interfaces;

public interface IUserService
{
    Task<UserResponseDto?> GetUserByIdAsync(int id);
    Task<UserResponseDto> CreateUserAsync(UserCreateDto userCreateDto);
    Task<bool> UserExistsAsync(string email, string username);
    Task<AuthResponseDto> LoginAsync(LoginRequestDto loginRequestDto); 
    Task<AuthResponseDto> RefreshTokenAsync(string refreshToken);
    Task<bool> LogoutAsync(int userId);
}