using System;
using System.Collections.Generic;
using System.Text;

namespace AI.Assistant.Application.Models
{
    public class ChatResponse
    {
        public string ConversationId { get; set; }= string.Empty;
        public string UserMessage { get; set; } = string.Empty;
        public string AssistantMessage { get; set; } = string.Empty;
    }
}
