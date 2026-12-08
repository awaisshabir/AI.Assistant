using AI.Assistant.Application.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AI.Assistant.Application.Interfaces
{
    public interface IChatService
    {
        Task<ChatResponse> SendMessageAsync(string conversationId, 
                string userMessage,
                CancellationToken cancellationToken = default);
    }
}
