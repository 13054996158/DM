using ChatApp.Models;
using System.Text;
using System.Text.Json;

namespace ChatApp.Services
{
    public class DeepSeekService : IDeepSeekService
    {
        private readonly HttpClient _httpClient;
        private readonly DatabaseChatHistoryService _chatHistoryService;
        private readonly string _apiKey;
        private readonly string _apiUrl = "https://api.deepseek.com/v1/chat/completions";

        public DeepSeekService(IHttpClientFactory httpClientFactory, DatabaseChatHistoryService chatHistoryService, IConfiguration configuration)
        {
            _httpClient = httpClientFactory.CreateClient("DeepSeek");
            _chatHistoryService = chatHistoryService;
            _apiKey = configuration["DeepSeek:ApiKey"] ?? "sk-5c2a6915c85d4d3a83146e8d9721c799";
            
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
        }

        public async Task<ChatResponse> SendMessageAsync(string message, string? sessionId = null, int? userId = null)
        {
            try
            {
                // 生成或获取会话ID
                sessionId ??= Guid.NewGuid().ToString();

                // 获取历史消息
                var history = userId.HasValue 
                    ? await _chatHistoryService.GetChatHistoryAsync(sessionId, userId.Value)
                    : new List<ChatMessage>();
                
                // 添加系统提示词，要求简短回复
                if (!history.Any(h => h.Role == "system"))
                {
                    var systemMessage = new ChatMessage
                    {
                        SessionId = sessionId,
                        UserId = userId ?? 0,
                        Role = "system",
                        Content = "请用简洁明了的语言回复，尽量控制在100字以内。直接回答问题，不要过多的解释。",
                        Timestamp = DateTime.Now
                    };
                    history.Insert(0, systemMessage);
                }

                // 添加用户消息到历史
                var userMessage = new ChatMessage
                {
                    SessionId = sessionId,
                    UserId = userId ?? 0, // 如果没有用户ID，使用0（匿名用户）
                    Role = "user",
                    Content = message,
                    Timestamp = DateTime.Now
                };
                history.Add(userMessage);

                // 构建DeepSeek API请求
                var request = new DeepSeekRequest
                {
                    Model = "deepseek-chat",
                    Messages = history.Select(h => new DeepSeekMessage
                    {
                        Role = h.Role,
                        Content = h.Content
                    }).ToList(),
                    Temperature = 0.3, // 降低随机性，提高响应速度
                    MaxTokens = 300, // 进一步减少最大token数，加快响应
                    TopP = 0.9 // 添加TopP参数，进一步控制输出长度
                };

                var json = JsonSerializer.Serialize(request, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // 调用DeepSeek API
                var response = await _httpClient.PostAsync(_apiUrl, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var deepSeekResponse = JsonSerializer.Deserialize<DeepSeekResponse>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    });

                    if (deepSeekResponse?.Choices?.Count > 0)
                    {
                        var assistantMessage = deepSeekResponse.Choices[0].Message.Content;

                        // 添加助手回复到历史
                        var assistantMessageObj = new ChatMessage
                        {
                            SessionId = sessionId,
                            UserId = userId ?? 0, // 如果没有用户ID，使用0（匿名用户）
                            Role = "assistant",
                            Content = assistantMessage,
                            Timestamp = DateTime.Now
                        };
                        history.Add(assistantMessageObj);

                        // 保存更新后的历史
                        if (userId.HasValue)
                        {
                            await _chatHistoryService.SaveChatHistoryAsync(sessionId, history, userId.Value);
                        }

                        return new ChatResponse
                        {
                            Message = assistantMessage,
                            SessionId = sessionId,
                            Success = true
                        };
                    }
                }

                return new ChatResponse
                {
                    Message = "抱歉，我无法处理您的请求。",
                    SessionId = sessionId,
                    Success = false,
                    Error = $"API调用失败: {response.StatusCode}"
                };
            }
            catch (Exception ex)
            {
                return new ChatResponse
                {
                    Message = "抱歉，发生了错误。",
                    SessionId = sessionId ?? Guid.NewGuid().ToString(),
                    Success = false,
                    Error = ex.Message
                };
            }
        }
    }
}
