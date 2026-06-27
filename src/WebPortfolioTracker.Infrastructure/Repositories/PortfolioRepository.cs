using Microsoft.EntityFrameworkCore;
using WebPortfolioTracker.Application.Interfaces;
using WebPortfolioTracker.Domain.Entities;
using WebPortfolioTracker.Infrastructure.Persistence;

namespace WebPortfolioTracker.Infrastructure.Repositories;

public class PortfolioRepository(ApplicationDbContext context) : IPortfolioRepository
{
    public async Task<Portfolio?> GetByIdAsync(Guid id)
    {
        return await context.Portfolios
            .Include(p => p.Assets)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task AddAsync(Portfolio portfolio)
    {
        await context.Portfolios.AddAsync(portfolio);
        await context.SaveChangesAsync();
    }
}
