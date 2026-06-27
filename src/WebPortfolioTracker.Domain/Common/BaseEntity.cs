namespace WebPortfolioTracker.Domain.Common;

public abstract class BaseEntity
{
    public required Guid Id { get; init; }
    public required DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; set; }
}
