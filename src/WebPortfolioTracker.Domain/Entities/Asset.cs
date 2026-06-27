using WebPortfolioTracker.Domain.Common;
using WebPortfolioTracker.Domain.Enums;

namespace WebPortfolioTracker.Domain.Entities;

public sealed class Asset : BaseEntity
{
    public required string Symbol { get; init; }
    public required string Name { get; init; }
    public required AssetType Type { get; init; }
    public required Currency Currency { get; init; }
    public required decimal Quantity { get; set; }
    public required decimal AverageCost { get; set; }
    public string? Sector { get; init; }
    public byte? AiScore { get; set; }
    public string? AiAnalysis { get; set; }

    public required Guid PortfolioId { get; init; }
    public required Portfolio Portfolio { get; init; }

    public ICollection<Transaction> Transactions { get; init; } = [];
}
