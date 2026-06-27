using WebPortfolioTracker.Domain.Common;
using WebPortfolioTracker.Domain.Enums;

namespace WebPortfolioTracker.Domain.Entities;

public sealed class Transaction : BaseEntity
{
    public required TransactionType Type { get; init; }
    public required Currency Currency { get; init; }
    public required decimal Quantity { get; init; }
    public required decimal PricePerUnit { get; init; }
    public required decimal TotalAmount { get; init; }
    public required DateTime ExecutedAt { get; init; }
    public string? Note { get; set; }

    public required Guid PortfolioId { get; init; }
    public required Portfolio Portfolio { get; init; }

    public required Guid AssetId { get; init; }
    public required Asset Asset { get; init; }
}
