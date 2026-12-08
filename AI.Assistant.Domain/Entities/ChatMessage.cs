using AI.Assistant.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace AI.Assistant.Domain.Entities
{
    public class ChatMessage
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string ConverstaionId { get; set; } = string.Empty;
        public MessageRole  Role { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
