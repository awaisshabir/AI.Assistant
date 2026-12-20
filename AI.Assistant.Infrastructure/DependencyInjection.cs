using AI.Assistant.Application.Interfaces;
using AI.Assistant.Infrastructure.AI;
using AI.Assistant.Infrastructure.Configurations;
using AI.Assistant.Infrastructure.Memory;
using AI.Assistant.Infrastructure.Storages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using OpenAI;
using System;
using System.ClientModel;
using System.Collections.Generic;
using System.Text;

namespace AI.Assistant.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions<OllamaOptions>()
                .Bind(configuration.GetSection(OllamaOptions.SectionName))
                .Validate(options => Uri.TryCreate(options.BaseUrl, uriKind: UriKind.Absolute, out _), "Invalid Ollama BaseUrl.")
                .Validate(options => !string.IsNullOrWhiteSpace(options.Model), "Invalid Ollama Model.")
                .ValidateOnStart();

            services.AddSingleton(sp =>
            {
                var options = sp.GetRequiredService<IOptions<OllamaOptions>>().Value;

                var client = new OpenAIClient(new ApiKeyCredential(options.ApiKey), new OpenAIClientOptions
                {
                    Endpoint = new Uri(options.BaseUrl)
                });
                return client.GetChatClient(options.Model);
            });


            services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(configuration.GetConnectionString("DefaultConnection")));
            //services.AddSingleton<IAIService, OpenAIService>();
            services.AddSingleton<IAIService, AgentService>();
            services.AddSingleton<IChatMemory, PersistenceMemory>();


            return services;
        }
    }
}
