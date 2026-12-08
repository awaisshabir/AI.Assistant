# AI Assistant

A sophisticated multi-layered .NET 10 console application that provides document intelligence assistance through AI-powered conversations. Built with Clean Architecture principles, this project demonstrates integration with OpenAI's chat API and maintains conversation history for contextual interactions.

## 🎯 Features

- **Interactive AI Chat Console** - Real-time conversational interface with an AI assistant
- **Conversation History Management** - In-memory chat history tracking for context-aware responses
- **Document Intelligence** - Specialized in document analysis and information extraction
- **Clean Architecture** - Separation of concerns across Domain, Application, and Infrastructure layers
- **Dependency Injection** - Built-in IoC container using Microsoft.Extensions.DependencyInjection
- **Configuration Management** - Flexible application settings via appsettings.json
- **.NET 10 Native** - Leverages the latest .NET 10 features with nullable reference types and implicit usings

## 🏗️ Project Architecture

The solution follows **Clean Architecture** principles with four main projects:

### 1. **AI.Assistant.Domain**
Core business logic and domain models - independent of frameworks and external dependencies.
```
├── Entities/
│   └── ChatMessage.cs          # Core message entity with metadata
└── Enums/
	└── MessageRole.cs          # Message role enumeration (User, Assistant, System)
```

**Key Features:**
- `ChatMessage`: Represents a single message with role, content, timestamp, and conversation tracking
- `MessageRole`: Enum supporting User, Assistant, and System roles

### 2. **AI.Assistant.Application**
Application-specific business rules and use cases - orchestrates domain logic.
```
├── Interfaces/
│   ├── IAIService.cs           # AI provider abstraction
│   ├── IChatMemory.cs          # Chat storage abstraction  
│   └── IChatService.cs         # Main chat orchestration
├── Services/
│   └── ChatService.cs          # Chat orchestration implementation
├── Models/
│   └── ChatResponse.cs         # Response DTO
└── DependencyInjection.cs      # Service registration
```

**Key Components:**
- `ChatService`: Orchestrates messagesending, history retrieval, and AI responses
- Dependency Injection setup for application services

### 3. **AI.Assistant.Infrastructure**
External service implementations and data access - handles technical details.
```
├── AI/
│   └── OpenAIService.cs        # OpenAI API integration
├── Memory/
│   └── InMemoryChatMemory.cs   # In-memory history storage
├── Configurations/
│   └── OllamaOptions.cs        # Configuration POCO
└── DependencyInjection.cs      # Infrastructure service registration
```

**Key Components:**
- `OpenAIService`: Implements ChatGPT integration with conversation context
- `InMemoryChatMemory`: Manages conversation history in memory
- Configuration options for API endpoints and models

### 4. **AI.Assistant.Console**
Console application entry point - user interface.
```
├── Program.cs                  # Application startup and REPL loop
└── appsettings.json            # Configuration settings
```

## 🔄 Application Flow

```
┌──────────────────────────────────────────┐
│      Console Application (UI)            │
│  - Reads user input                      │
│  - Displays AI responses                 │
└──────────────┬──────────────────────────┘
			   │
			   ▼
┌──────────────────────────────────────────┐
│      ChatService (Orchestration)         │
│  1. Retrieve conversation history        │
│  2. Store user message                   │
│  3. Request AI response                  │
│  4. Store assistant message              │
└──────────────┬──────────────────────────┘
			   │
		┌──────┴──────┐
		▼             ▼
   ┌─────────┐   ┌──────────────┐
   │IChatMemory    │  IAIService  │
   │(History)     │ (OpenAI)     │
   └─────────┘   └──────────────┘
		│             │
		▼             ▼
   ┌─────────────────────────────┐
   │   Infrastructure Layer      │
   │  - InMemoryChatMemory      │
   │  - OpenAIService           │
   └─────────────────────────────┘
```

## 📋 Prerequisites

- **.NET 10 SDK** or later
- **OpenAI API Key** (or compatible LLM service)
- **Visual Studio 2026** (recommended) or any .NET 10 compatible IDE
- **Windows/Linux/macOS** (cross-platform compatible)

## 🚀 Getting Started

### 1. Clone the Repository
```bash
git clone https://github.com/awaisshabir/AI.Assistant.git
cd AI.Assistant
```

### 2. Configure API Settings
Edit `AI.Assisttant.Console/appsettings.json`:
```json
{
  "Ollama": {
	"BaseUrl": "https://api.openai.com/v1",
	"Model": "gpt-4",
	"ApiKey": "your-api-key-here"
  }
}
```

**Configuration Options:**
- `BaseUrl`: The API endpoint URL (e.g., OpenAI, Ollama, or compatible service)
- `Model`: The model identifier (e.g., "gpt-4", "gpt-3.5-turbo", "gpt-oss-120b")
- `ApiKey`: Your authentication key for the service

### 3. Build the Solution
```bash
dotnet build
```

### 4. Run the Application
```bash
cd AI.Assisttant.Console
dotnet run
```

## 💬 Usage

Once the application is running, you'll see:
```
===========================================AI Assistant===========================================
Type 'exit' to quit the application.

You: 
```

Start typing your questions or prompts:
- **Regular interaction**: Type your message and press Enter
- **Exit application**: Type `exit` and press Enter
- **Empty input**: Press Enter without text to skip (no action)

### Example Conversation
```
You: What are the key sections of a contract?
AI: Key sections of a legal contract typically include:
1. Parties involved
2. Scope of work
3. Terms and conditions
...

You: Can you summarize this document?
AI: Based on the previous context, I can help summarize...

You: exit
```

## 🔧 Technical Details

### Dependencies
- **OpenAI SDK** (v2.15.0): Official OpenAI .NET client library
- **Microsoft.Extensions.DependencyInjection.Abstractions** (v11.0.0): Service registration
- **Microsoft.Extensions.Options.ConfigurationExtensions** (v11.0.0): Configuration binding

### Key Interfaces

#### IChatService
```csharp
public interface IChatService
{
	Task<ChatResponse> SendMessageAsync(
		string conversationId, 
		string userMessage, 
		CancellationToken cancellationToken = default);
}
```

#### IChatMemory
```csharp
public interface IChatMemory
{
	Task<List<ChatMessage>> GetHistoryAsync(
		string conversationId, 
		CancellationToken cancellationToken = default);

	Task AddMessageAsync(
		ChatMessage message, 
		CancellationToken cancellationToken = default);
}
```

#### IAIService
```csharp
public interface IAIService
{
	Task<string> GetResponseAsync(
		string systemPrompt,
		IReadOnlyList<ChatMessage> conversationHistory,
		CancellationToken cancellationToken = default);
}
```

## 🎓 Learning Resources

This project demonstrates:
- **Clean Architecture**: Separation of layers (Domain → Application → Infrastructure)
- **Dependency Inversion**: Interfaces drive implementation dependencies
- **Service Locator Pattern**: IoC container for service resolution
- **Async/Await**: Proper async programming with cancellation tokens
- **Configuration Management**: External settings without hardcoding
- **AI Integration**: Working with Large Language Models via REST APIs

## 📝 Notes

- **In-Memory Storage**: Conversation history is stored in memory and will be lost on application restart. For persistence, implement a database-backed `IChatMemory`
- **Typo Alert**: The Console project folder is named `AI.Assisttant.Console` (extra 't'). Consider renaming for consistency
- **Error Handling**: Current error handling can be enhanced with specific exception types and logging
- **Configuration**: The API key is visible in appsettings.json - use User Secrets or environment variables in production

## 🔐 Security Considerations

- Never commit API keys to version control
- Use **User Secrets** for local development:
  ```bash
  dotnet user-secrets init
  dotnet user-secrets set "Ollama:ApiKey" "your-api-key"
  ```
- Use **environment variables** for production deployments
- Consider implementing rate limiting and input validation

## 🛣️ Future Enhancements

- [ ] Persistent chat history (SQL Server, MongoDB, PostgreSQL)
- [ ] Web API layer (ASP.NET Core)
- [ ] User authentication and authorization
- [ ] Multiple AI provider support (Claude, Gemini, local Ollama)
- [ ] Logging and observability (Serilog, Application Insights)
- [ ] Unit and integration tests
- [ ] Document upload and processing
- [ ] Chat export functionality
- [ ] Rate limiting and throttling

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 👤 Author

**Awais Shabir**
- GitHub: [@awaisshabir](https://github.com/awaisshabir)
- Repository: [AI.Assistant](https://github.com/awaisshabir/AI.Assistant)

## 💬 Support

For issues, questions, or suggestions, please open an issue on the GitHub repository.

---

**Built with ❤️ using .NET 10 and Clean Architecture**
