using WebPortfolioTracker.Domain.Entities;

namespace WebPortfolioTracker.Application.Interfaces;

public interface IPortfolioRepository
{
    Task<Portfolio?> GetByIdAsync(Guid id);
    Task AddAsync(Portfolio portfolio);
}
