using AI.Assistant.Application.Interfaces;
using AI.Assistant.Domain.Entities;
using AI.Assistant.Domain.Enums;
using OpenAI.Chat;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace AI.Assistant.Infrastructure.AI
{
    public class OpenAIService : IAIService
    {
        private readonly OpenAI.Chat.ChatClient _client;
        public OpenAIService(OpenAI.Chat.ChatClient chatClient)
        {
            _client = chatClient;
        }
        public async Task<string> GetResponseAsync(string systemPrompt,
            IReadOnlyList<Domain.Entities.ChatMessage> conversationHistory,
            CancellationToken cancellationToken = default)
        {
            var messages = new List<OpenAI.Chat.ChatMessage>()
            {
                new SystemChatMessage(systemPrompt)
            };

            foreach (var message in conversationHistory)
            {
                switch (message.Role)
                {
                    case MessageRole.User:
                        messages.Add(new UserChatMessage(message.Content));
                        break;
                    case MessageRole.Assistant:
                        messages.Add(new AssistantChatMessage(message.Content));
                        break;
                    case MessageRole.System:
                        messages.Add(new SystemChatMessage(message.Content));
                        break;
                    default:
                        throw new InvalidOperationException($"Unknown role: {message.Role}");
                }

            }
            var response = await _client.CompleteChatAsync(
                messages: messages,
                cancellationToken: cancellationToken);

            var result = response.Value.Content.FirstOrDefault()?.Text ?? string.Empty;

            if(string.IsNullOrEmpty(result))
            {
                throw new InvalidOperationException("The AI provide returned an empty response.");
            }

            return result;
        }


    }
}


