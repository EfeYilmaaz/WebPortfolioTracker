using WebPortfolioTracker.Domain.Entities;

namespace WebPortfolioTracker.Application.Interfaces;

public interface ITransactionRepository
{
    Task AddAsync(Transaction transaction);
    Task<List<Transaction>> GetByPortfolioIdAsync(Guid portfolioId);
}
