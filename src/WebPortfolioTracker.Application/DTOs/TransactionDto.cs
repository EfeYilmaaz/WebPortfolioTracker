using WebPortfolioTracker.Domain.Enums;

namespace WebPortfolioTracker.Application.DTOs;

public record TransactionDto(
    Guid Id,
    TransactionType Type,
    Currency Currency,
    decimal Quantity,
    decimal PricePerUnit,
    decimal TotalAmount,
    DateTime ExecutedAt,
    Guid PortfolioId,
    Guid AssetId);
