using AI.Assistant.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AI.Assistant.Application.Interfaces
{
    public interface IAIService
    {
        Task<string> GetResponseAsync(string prompt, IReadOnlyList<ChatMessage> conversationHistory, CancellationToken cancellationToken = default);
    }
}
