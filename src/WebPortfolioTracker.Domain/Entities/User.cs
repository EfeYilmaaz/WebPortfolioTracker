using WebPortfolioTracker.Domain.Common;

namespace WebPortfolioTracker.Domain.Entities;

public sealed class User : BaseEntity
{
    public required string FullName { get; init; }
    public required string Email { get; init; }
    public required string PasswordHash { get; set; }

    public ICollection<Portfolio> Portfolios { get; init; } = [];
}
