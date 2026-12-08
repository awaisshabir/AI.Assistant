using AI.Assistant.Application.Interfaces;
using AI.Assistant.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace AI.Assistant.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IChatService, ChatService>();
            return services;
        }
        
    }
}
