using ChatApp.Models;
using ChatApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ChatApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // 需要认证
    public class ChatController : ControllerBase
    {
        private readonly IDeepSeekService _deepSeekService;
        private readonly DatabaseChatHistoryService _chatHistoryService;

        public ChatController(IDeepSeekService deepSeekService, DatabaseChatHistoryService chatHistoryService)
        {
            _deepSeekService = deepSeekService;
            _chatHistoryService = chatHistoryService;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
            {
                return userId;
            }
            throw new UnauthorizedAccessException("用户未认证");
        }

        [HttpPost("send")]
        public async Task<ActionResult<ChatResponse>> SendMessage([FromBody] ChatRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest(new ChatResponse
                {
                    Success = false,
                    Error = "消息不能为空"
                });
            }

            var userId = GetCurrentUserId();
            var response = await _deepSeekService.SendMessageAsync(request.Message, request.SessionId, userId);
            return Ok(response);
        }

        [HttpGet("history/{sessionId}")]
        public async Task<ActionResult<List<ChatMessage>>> GetChatHistory(string sessionId)
        {
            var userId = GetCurrentUserId();
            var history = await _chatHistoryService.GetChatHistoryAsync(sessionId, userId);
            return Ok(history);
        }

        [HttpDelete("history/{sessionId}")]
        public async Task<ActionResult> ClearChatHistory(string sessionId)
        {
            var userId = GetCurrentUserId();
            await _chatHistoryService.ClearChatHistoryAsync(sessionId, userId);
            return Ok(new { message = "聊天历史已清空" });
        }

        [HttpGet("sessions")]
        public async Task<ActionResult<List<string>>> GetSessions()
        {
            var userId = GetCurrentUserId();
            var sessions = await _chatHistoryService.GetSessionIdsAsync(userId);
            return Ok(sessions);
        }

        [HttpGet("sessions-with-details")]
        public async Task<ActionResult<List<object>>> GetSessionsWithDetails()
        {
            var userId = GetCurrentUserId();
            var sessions = await _chatHistoryService.GetSessionsWithDetailsAsync(userId);
            return Ok(sessions.Select(s => new {
                sessionId = s.SessionId,
                title = string.IsNullOrEmpty(s.Title) ? GenerateSessionTitle(s) : s.Title,
                createdAt = s.CreatedAt,
                updatedAt = s.UpdatedAt,
                messageCount = s.Messages?.Count ?? 0
            }));
        }

        private string GenerateSessionTitle(ChatSession session)
        {
            if (session.Messages?.Any() == true)
            {
                var firstUserMessage = session.Messages
                    .FirstOrDefault(m => m.Role == "user");
                
                if (firstUserMessage != null)
                {
                    var title = firstUserMessage.Content.Length > 20 
                        ? firstUserMessage.Content.Substring(0, 20) + "..."
                        : firstUserMessage.Content;
                    return title;
                }
            }
            
            return $"对话 {session.CreatedAt:MM-dd HH:mm}";
        }

        [HttpDelete("sessions")]
        public async Task<ActionResult> ClearAllSessions()
        {
            var userId = GetCurrentUserId();
            await _chatHistoryService.ClearAllHistoriesAsync(userId);
            return Ok(new { message = "所有聊天历史已清空" });
        }
    }
}