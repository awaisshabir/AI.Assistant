using AI.Assistant.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AI.Assistant.Application.Interfaces
{
    public interface IChatMemory
    {
        Task<List<ChatMessage>> GetHistoryAsync(string conversationId, CancellationToken cancellationToken = default);
        Task AddMessageAsync(ChatMessage message, CancellationToken cancellationToken = default);
    }
}
