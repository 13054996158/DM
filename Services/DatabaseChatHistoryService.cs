using ChatApp.Data;
using ChatApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Services
{
    public class DatabaseChatHistoryService
    {
        private readonly ChatDbContext _context;

        public DatabaseChatHistoryService(ChatDbContext context)
        {
            _context = context;
        }

        public async Task<List<ChatMessage>> GetChatHistoryAsync(string sessionId, int userId)
        {
            return await _context.ChatMessages
                .Where(m => m.SessionId == sessionId && m.UserId == userId)
                .OrderBy(m => m.Timestamp)
                .ToListAsync();
        }

        public async Task SaveChatMessageAsync(ChatMessage message)
        {
            _context.ChatMessages.Add(message);
            await _context.SaveChangesAsync();
        }

        public async Task SaveChatHistoryAsync(string sessionId, List<ChatMessage> history, int userId)
        {
            // 确保会话存在
            var session = await _context.ChatSessions
                .FirstOrDefaultAsync(s => s.SessionId == sessionId && s.UserId == userId);
            
            if (session == null)
            {
                session = new ChatSession
                {
                    SessionId = sessionId,
                    UserId = userId,
                    Title = $"对话 {sessionId.Substring(0, 8)}...",
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };
                _context.ChatSessions.Add(session);
                await _context.SaveChangesAsync(); // 先保存会话
            }
            else
            {
                session.UpdatedAt = DateTime.Now;
            }

            // 删除现有消息
            var existingMessages = await _context.ChatMessages
                .Where(m => m.SessionId == sessionId && m.UserId == userId)
                .ToListAsync();
            
            _context.ChatMessages.RemoveRange(existingMessages);
            await _context.SaveChangesAsync(); // 先保存删除操作

            // 重新设置消息的ID，确保没有冲突
            foreach (var message in history)
            {
                message.Id = 0; // 让数据库自动生成新ID
                message.UserId = userId; // 确保用户ID正确
            }

            // 添加新消息
            _context.ChatMessages.AddRange(history);
            await _context.SaveChangesAsync();
        }

        public async Task ClearChatHistoryAsync(string sessionId, int userId)
        {
            var messages = await _context.ChatMessages
                .Where(m => m.SessionId == sessionId && m.UserId == userId)
                .ToListAsync();
            
            _context.ChatMessages.RemoveRange(messages);
            await _context.SaveChangesAsync();
        }

        public async Task<List<string>> GetSessionIdsAsync(int userId)
        {
            return await _context.ChatSessions
                .Where(s => s.UserId == userId)
                .Select(s => s.SessionId)
                .ToListAsync();
        }

        public async Task<List<ChatSession>> GetSessionsWithDetailsAsync(int userId)
        {
            return await _context.ChatSessions
                .Where(s => s.UserId == userId)
                .Include(s => s.Messages.OrderBy(m => m.Timestamp).Take(1))
                .OrderByDescending(s => s.UpdatedAt)
                .ToListAsync();
        }

        public async Task ClearAllHistoriesAsync(int userId)
        {
            var userMessages = await _context.ChatMessages
                .Where(m => m.UserId == userId)
                .ToListAsync();
            var userSessions = await _context.ChatSessions
                .Where(s => s.UserId == userId)
                .ToListAsync();
                
            _context.ChatMessages.RemoveRange(userMessages);
            _context.ChatSessions.RemoveRange(userSessions);
            await _context.SaveChangesAsync();
        }

        public async Task<ChatSession?> GetSessionAsync(string sessionId, int userId)
        {
            return await _context.ChatSessions
                .Include(s => s.Messages)
                .FirstOrDefaultAsync(s => s.SessionId == sessionId && s.UserId == userId);
        }

        public async Task SaveSessionAsync(ChatSession session)
        {
            var existingSession = await _context.ChatSessions
                .FirstOrDefaultAsync(s => s.SessionId == session.SessionId && s.UserId == session.UserId);

            if (existingSession != null)
            {
                existingSession.Title = session.Title;
                existingSession.UpdatedAt = DateTime.Now;
            }
            else
            {
                _context.ChatSessions.Add(session);
            }

            await _context.SaveChangesAsync();
        }

        public async Task UpdateSessionTitleAsync(string sessionId, string title, int userId)
        {
            var session = await _context.ChatSessions
                .FirstOrDefaultAsync(s => s.SessionId == sessionId && s.UserId == userId);

            if (session != null)
            {
                session.Title = title;
                session.UpdatedAt = DateTime.Now;
                await _context.SaveChangesAsync();
            }
        }
    }
}