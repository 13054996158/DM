-- 用户查询示例 SQL
-- 数据库：SQLite (chat.db)
-- 表名：Users

-- 1. 查看所有用户
SELECT * FROM Users;

-- 2. 查看活跃用户
SELECT * FROM Users WHERE IsActive = 1;

-- 3. 根据用户名查找用户
SELECT * FROM Users WHERE Username = 'your_username';

-- 4. 根据邮箱查找用户
SELECT * FROM Users WHERE Email = 'user@example.com';

-- 5. 查找最近登录的用户
SELECT * FROM Users 
ORDER BY LastLoginAt DESC 
LIMIT 10;

-- 6. 查找最近注册的用户
SELECT * FROM Users 
ORDER BY CreatedAt DESC 
LIMIT 10;

-- 7. 统计用户数量
SELECT COUNT(*) as 总用户数 FROM Users;
SELECT COUNT(*) as 活跃用户数 FROM Users WHERE IsActive = 1;

-- 8. 查找用户及其聊天会话数量
SELECT 
    u.Id,
    u.Username,
    u.Email,
    u.CreatedAt,
    u.LastLoginAt,
    COUNT(cs.SessionId) as 会话数量
FROM Users u
LEFT JOIN ChatSessions cs ON u.Id = cs.UserId
GROUP BY u.Id, u.Username, u.Email, u.CreatedAt, u.LastLoginAt;

-- 9. 查找用户及其消息数量
SELECT 
    u.Id,
    u.Username,
    COUNT(cm.Id) as 消息数量
FROM Users u
LEFT JOIN ChatMessages cm ON u.Id = cm.UserId
GROUP BY u.Id, u.Username;

-- 10. 查找特定时间段注册的用户
SELECT * FROM Users 
WHERE CreatedAt >= '2024-01-01' 
AND CreatedAt < '2025-01-01';

-- 11. 模糊搜索用户名
SELECT * FROM Users 
WHERE Username LIKE '%search_term%';

-- 12. 查找用户的完整信息（不包含密码）
SELECT 
    Id,
    Username,
    Email,
    CreatedAt,
    LastLoginAt,
    IsActive,
    CASE 
        WHEN IsActive = 1 THEN '活跃'
        ELSE '已禁用'
    END as 状态
FROM Users;
