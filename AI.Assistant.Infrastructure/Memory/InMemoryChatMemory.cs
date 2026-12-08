using AI.Assistant.Application.Interfaces;
using AI.Assistant.Domain.Entities;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace AI.Assistant.Infrastructure.Memory
{
    public class InMemoryChatMemory
        : IChatMemory
    {
        private readonly Dictionary<string, List<ChatMessage>> _conversations = new();

        public async Task<List<ChatMessage>> GetHistoryAsync(string conversationId, CancellationToken cancellationToken = default)
        {


            if (!_conversations.TryGetValue(conversationId, out var messages))
            {
                return new List<ChatMessage>();
            }
            return messages.OrderBy(message => message.CreatedAt).ToList();


        }
        public  Task AddMessageAsync(ChatMessage message, CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(message.ConverstaionId, nameof(message.ConverstaionId));
            ArgumentException.ThrowIfNullOrWhiteSpace(message.Content, nameof(message.Content));

            if (!_conversations.TryGetValue(message.ConverstaionId  , out var messages))
            {
                messages = new List<ChatMessage>();
                _conversations[message.ConverstaionId] = messages;
            }
            messages.Add(message);
            return Task.CompletedTask;


        }
        
    }
}
