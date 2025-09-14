using ChatApp.Models;
using System.Collections.Concurrent;

namespace ChatApp.Services
{
    public class ChatHistoryService
    {
        private readonly ConcurrentDictionary<string, List<ChatMessage>> _chatHistories = new();

        public List<ChatMessage> GetChatHistory(string sessionId)
        {
            return _chatHistories.GetOrAdd(sessionId, _ => new List<ChatMessage>());
        }

        public void SaveChatHistory(string sessionId, List<ChatMessage> history)
        {
            _chatHistories.AddOrUpdate(sessionId, history, (_, _) => history);
        }

        public void ClearChatHistory(string sessionId)
        {
            _chatHistories.TryRemove(sessionId, out _);
        }

        public List<string> GetSessionIds()
        {
            return _chatHistories.Keys.ToList();
        }

        public void ClearAllHistories()
        {
            _chatHistories.Clear();
        }
    }
}

