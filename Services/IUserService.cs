using ChatApp.Models;

namespace ChatApp.Services
{
    public interface IUserService
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest request);
        Task<AuthResponse> LoginAsync(LoginRequest request);
        Task<UserInfo?> GetUserByIdAsync(int userId);
        Task<UserInfo?> GetUserByUsernameAsync(string username);
        Task<bool> UpdateLastLoginAsync(int userId);
    }
}
