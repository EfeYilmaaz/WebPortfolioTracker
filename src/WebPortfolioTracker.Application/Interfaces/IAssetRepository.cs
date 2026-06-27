using WebPortfolioTracker.Domain.Entities;

namespace WebPortfolioTracker.Application.Interfaces;

public interface IAssetRepository
{
    Task AddAsync(Asset asset);
}
