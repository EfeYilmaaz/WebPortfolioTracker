using Microsoft.EntityFrameworkCore;
using WebPortfolioTracker.Application.Interfaces;
using WebPortfolioTracker.Domain.Entities;
using WebPortfolioTracker.Infrastructure.Persistence;

namespace WebPortfolioTracker.Infrastructure.Repositories;

public class TransactionRepository(ApplicationDbContext context) : ITransactionRepository
{
    public async Task AddAsync(Transaction transaction)
    {
        await context.Transactions.AddAsync(transaction);
        await context.SaveChangesAsync();
    }

    public async Task<List<Transaction>> GetByPortfolioIdAsync(Guid portfolioId)
    {
        return await context.Transactions
            .Where(t => t.PortfolioId == portfolioId)
            .OrderByDescending(t => t.ExecutedAt)
            .ToListAsync();
    }
}
