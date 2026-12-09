using AI.Assistant.Application.Interfaces;
using AI.Assistant.Domain.Entities;
using AI.Assistant.Infrastructure.Storages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AI.Assistant.Infrastructure.Memory
{
    public class PersistenceMemory : IChatMemory
    {
        private readonly ApplicationDbContext dbContext;
        public PersistenceMemory(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<List<ChatMessage>> GetHistoryAsync(string conversationId, CancellationToken cancellationToken = default)
        {
            return await dbContext.ChatMessages.AsNoTracking()
                .Where(m => m.ConverstaionId == conversationId)
                .OrderBy(m => m.CreatedAt)
                .ThenBy(m => m.Id)
                .ToListAsync(cancellationToken);
        }
        public async Task AddMessageAsync(ChatMessage message, CancellationToken cancellationToken = default)
        {
            await dbContext.ChatMessages.AddAsync(message, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
