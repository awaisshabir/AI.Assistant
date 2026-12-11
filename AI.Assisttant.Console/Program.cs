
using AI.Assistant.Application;
using AI.Assistant.Application.Interfaces;
using AI.Assistant.Infrastructure;
using AI.Assistant.Infrastructure.Storages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;


namespace AI.Assisttant
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var builder = Host.CreateApplicationBuilder(args);
            builder.Logging.ClearProviders();
            builder.Services.AddApplication();
            builder.Services.AddInfrastructure(builder.Configuration);

            using var host = builder.Build();
            using var scope = host.Services.CreateScope();

            //// Apply migrations to ensure the database schema is up-to-date
            //var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            //await dbContext.Database.MigrateAsync();

            var chatService = scope.ServiceProvider.GetRequiredService<IChatService>();
            var conversationId = Guid.NewGuid().ToString();

            Console.WriteLine("===========================================AI Assistant===========================================");
            Console.WriteLine("Type 'exit' to quit the application.");
            Console.WriteLine();
            Console.WriteLine();

            while (true)
            {
                Console.Write("You: ");
                var userInput = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(userInput))
                {
                    
                    continue;
                }
                if (userInput.Equals("exit", StringComparison.OrdinalIgnoreCase))
                    break;
                try
                {

                    var response = await chatService.SendMessageAsync(conversationId, userInput);
                    Console.WriteLine();
                    Console.WriteLine($"AI: {response.AssistantMessage}");
                    Console.WriteLine();
                }
                catch (Exception)
                {

                    throw;
                }
              
            }

        }
    }
}
