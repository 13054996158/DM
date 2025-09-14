using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ChatApp.Data;
using ChatApp.Models;

namespace ChatApp.Controllers
{
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly ChatDbContext _context;

        public AdminController(ChatDbContext context)
        {
            _context = context;
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            try
            {
                // 获取所有用户
                var users = await _context.Users
                    .OrderByDescending(u => u.CreatedAt)
                    .Select(u => new
                    {
                        u.Id,
                        u.Username,
                        u.Email,
                        u.CreatedAt,
                        u.LastLoginAt,
                        u.IsActive
                    })
                    .ToListAsync();

                // 计算统计信息
                var today = DateTime.Today;
                var stats = new
                {
                    totalUsers = users.Count,
                    activeUsers = users.Count(u => u.IsActive),
                    todayUsers = users.Count(u => u.CreatedAt.Date == today),
                    totalSessions = await _context.ChatSessions.CountAsync()
                };

                return Ok(new
                {
                    success = true,
                    users = users,
                    stats = stats
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "获取用户数据失败: " + ex.Message
                });
            }
        }

        [HttpGet("sessions")]
        public async Task<IActionResult> GetSessions()
        {
            try
            {
                var sessions = await _context.ChatSessions
                    .Include(s => s.User)
                    .OrderByDescending(s => s.CreatedAt)
                    .Select(s => new
                    {
                        s.SessionId,
                        s.Title,
                        s.CreatedAt,
                        s.UpdatedAt,
                        UserName = s.User.Username,
                        MessageCount = s.Messages.Count
                    })
                    .ToListAsync();

                return Ok(new
                {
                    success = true,
                    sessions = sessions
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "获取会话数据失败: " + ex.Message
                });
            }
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            try
            {
                var today = DateTime.Today;
                var thisWeek = today.AddDays(-7);
                var thisMonth = today.AddDays(-30);

                var stats = new
                {
                    totalUsers = await _context.Users.CountAsync(),
                    activeUsers = await _context.Users.CountAsync(u => u.IsActive),
                    todayUsers = await _context.Users.CountAsync(u => u.CreatedAt.Date == today),
                    weekUsers = await _context.Users.CountAsync(u => u.CreatedAt >= thisWeek),
                    monthUsers = await _context.Users.CountAsync(u => u.CreatedAt >= thisMonth),
                    totalSessions = await _context.ChatSessions.CountAsync(),
                    totalMessages = await _context.ChatMessages.CountAsync(),
                    todaySessions = await _context.ChatSessions.CountAsync(s => s.CreatedAt.Date == today),
                    todayMessages = await _context.ChatMessages.CountAsync(m => m.Timestamp.Date == today)
                };

                return Ok(new
                {
                    success = true,
                    stats = stats
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "获取统计数据失败: " + ex.Message
                });
            }
        }
    }
}
