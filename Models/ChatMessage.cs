namespace ChatApp.Models
{
    public class ChatMessage
    {
        public int Id { get; set; }
        public string SessionId { get; set; } = string.Empty;
        public int UserId { get; set; } // 添加用户ID关联
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }

    public class ChatSession
    {
        public string SessionId { get; set; } = string.Empty;
        public int UserId { get; set; } // 添加用户ID关联
        public string Title { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public List<ChatMessage> Messages { get; set; } = new();
        
        // 导航属性
        public User User { get; set; } = null!;
    }

    public class ChatRequest
    {
        public string Message { get; set; } = string.Empty;
        public string? SessionId { get; set; }
    }

    public class ChatResponse
    {
        public string Message { get; set; } = string.Empty;
        public string SessionId { get; set; } = string.Empty;
        public bool Success { get; set; }
        public string? Error { get; set; }
    }

    public class DeepSeekRequest
    {
        public string Model { get; set; } = "deepseek-chat";
        public List<DeepSeekMessage> Messages { get; set; } = new();
        public double Temperature { get; set; } = 0.7;
        public int MaxTokens { get; set; } = 2000;
        public double TopP { get; set; } = 1.0;
    }

    public class DeepSeekMessage
    {
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }

    public class DeepSeekResponse
    {
        public string Id { get; set; } = string.Empty;
        public string Object { get; set; } = string.Empty;
        public long Created { get; set; }
        public string Model { get; set; } = string.Empty;
        public List<DeepSeekChoice> Choices { get; set; } = new();
        public DeepSeekUsage? Usage { get; set; }
    }

    public class DeepSeekChoice
    {
        public int Index { get; set; }
        public DeepSeekMessage Message { get; set; } = new();
        public string FinishReason { get; set; } = string.Empty;
    }

    public class DeepSeekUsage
    {
        public int PromptTokens { get; set; }
        public int CompletionTokens { get; set; }
        public int TotalTokens { get; set; }
    }
}
