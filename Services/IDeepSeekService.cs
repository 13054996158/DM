using ChatApp.Models;

namespace ChatApp.Services
{
    public interface IDeepSeekService
    {
        Task<ChatResponse> SendMessageAsync(string message, string? sessionId = null, int? userId = null);
    }
}

