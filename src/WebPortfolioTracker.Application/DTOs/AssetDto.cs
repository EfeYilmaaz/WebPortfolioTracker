namespace WebPortfolioTracker.Application.DTOs;

public record AssetDto(Guid Id, string Symbol, string Name, decimal Quantity, decimal AverageCost, Guid PortfolioId, decimal CurrentPrice, decimal CurrentValue);
