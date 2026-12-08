using AI.Assistant.Application.Interfaces;
using AI.Assistant.Application.Models;
using AI.Assistant.Domain.Entities;
using AI.Assistant.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace AI.Assistant.Application.Services
{
    public class ChatService : IChatService
    {
        private readonly IChatMemory _chatMemory;
        private readonly IAIService _aiService;

        public ChatService(IChatMemory storage, IAIService aiService)
        {
            _chatMemory = storage;
            _aiService = aiService;
        }

        public async Task<ChatResponse> SendMessageAsync(string conversationId, string userMessage, CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(conversationId, nameof(conversationId));
            ArgumentException.ThrowIfNullOrWhiteSpace(userMessage, nameof(userMessage));
            // 1. Retrieve conversation history from storage
            var history = await _chatMemory.GetHistoryAsync(conversationId, cancellationToken);

            // 2. save the user message to storage
            var userChatMessage = new ChatMessage
            {
                ConverstaionId = conversationId,
                Role = MessageRole.User,
                Content = userMessage
            };

            await _chatMemory.AddMessageAsync(userChatMessage, cancellationToken);

            // 3. include the current message in the AI context.
            history.Add(userChatMessage);

            const string systemPrompt = "You are a helpful AI document intelligence assistant." +
                                        " Answer clearly and accurately. Do not invent document information.";

            var assistantMessage = await _aiService.GetResponseAsync(systemPrompt
                            , history, cancellationToken);


            await _chatMemory.AddMessageAsync(new ChatMessage
            {
                ConverstaionId = conversationId,
                Role = MessageRole.Assistant,
                Content = assistantMessage
            }, cancellationToken);

            return new ChatResponse
            {
                ConversationId = conversationId,
                UserMessage = userMessage,
                AssistantMessage = assistantMessage
            };

        }
    }
}
