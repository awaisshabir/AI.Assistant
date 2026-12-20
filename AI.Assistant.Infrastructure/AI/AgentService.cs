using AI.Assistant.Application.Interfaces;
using AI.Assistant.Domain.Enums;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI.Chat;


namespace AI.Assistant.Infrastructure.AI
{
    /// <summary>
    /// IAIService implementation using the Microsoft Agent Framework (Microsoft.Agents.AI.OpenAI).
    /// Wraps the OpenAI-compatible ChatClient registered in DI in an AIAgent.
    /// </summary>
    public class AgentService : IAIService
    {
        // OpenAI-compatible client; endpoint, model and API key come from the "Ollama" config section.
        private readonly OpenAI.Chat.ChatClient chatClient;
        public AgentService(OpenAI.Chat.ChatClient chatClient) =>
            this.chatClient = chatClient;

        /// <summary>
        /// Sends the conversation history to the agent and returns the assistant's reply.
        /// </summary>
        /// <param name="systemPrompt">Becomes the agent's instructions.</param>
        /// <param name="conversationHistory">Stored messages, including the current user message.</param>
        /// <param name="cancellationToken">Cancels the request.</param>
        /// <exception cref="InvalidOperationException">Unknown role or empty response.</exception>
        public async Task<string> GetResponseAsync(string systemPrompt,
        IReadOnlyList<Domain.Entities.ChatMessage> conversationHistory,
        CancellationToken cancellationToken = default)
        {
            // Create the agent per call because the system prompt is passed per request.
            AIAgent agent = chatClient.AsAIAgent(instructions: systemPrompt, name: "DocAssistant");

            // Map domain messages to Microsoft.Extensions.AI messages
            // (full name used because Domain.Entities.ChatMessage has the same name).
            var messages = conversationHistory.Select(m => new Microsoft.Extensions.AI.ChatMessage(m.Role switch
            {
                MessageRole.User => ChatRole.User,
                MessageRole.Assistant => ChatRole.Assistant,
                MessageRole.System => ChatRole.System,
                _ => throw new InvalidOperationException($"Unknown role: {m.Role}")
            }, m.Content)).ToList();

            // Run the agent with the full history; persistence is handled by IChatMemory, not the agent.
            var response = await agent.RunAsync(messages, cancellationToken: cancellationToken);

            // response.Text joins all text parts; an empty reply is treated as an error.
            return string.IsNullOrWhiteSpace(response.Text)
                ? throw new InvalidOperationException("The AI provider returned an empty response.")
                : response.Text;
        }
    }
}

