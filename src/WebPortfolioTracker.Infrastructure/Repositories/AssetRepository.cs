using WebPortfolioTracker.Application.Interfaces;
using WebPortfolioTracker.Domain.Entities;
using WebPortfolioTracker.Infrastructure.Persistence;

namespace WebPortfolioTracker.Infrastructure.Repositories;

public class AssetRepository(ApplicationDbContext context) : IAssetRepository
{
    public async Task AddAsync(Asset asset)
    {
        await context.Assets.AddAsync(asset);
        await context.SaveChangesAsync();
    }
}
