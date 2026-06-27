namespace WebPortfolioTracker.Application.DTOs;

public record PortfolioDto(Guid Id, string Name, Guid UserId)
{
    public List<AssetDto> Assets { get; init; } = [];
    public decimal TotalInvestedAmount { get; init; }
    public int TotalAssetCount { get; init; }
    public decimal CurrentTotalValue { get; init; }
    public decimal TotalProfitLoss { get; init; }
}
