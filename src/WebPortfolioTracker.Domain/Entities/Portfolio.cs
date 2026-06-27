using WebPortfolioTracker.Domain.Common;

namespace WebPortfolioTracker.Domain.Entities;

public sealed class Portfolio : BaseEntity
{
    public required string Name { get; init; }
    public string? Description { get; set; }

    public required Guid UserId { get; init; }
    public required User User { get; init; }

    public ICollection<Asset> Assets { get; init; } = [];
    public ICollection<Transaction> Transactions { get; init; } = [];
}
