using MediatR;
using WebPortfolioTracker.Domain.Enums;

namespace WebPortfolioTracker.Application.Features.Transactions.Commands.AddTransaction;

public record AddTransactionCommand(
    TransactionType Type,
    Currency Currency,
    decimal Quantity,
    decimal PricePerUnit,
    string? Note,
    Guid PortfolioId,
    Guid AssetId) : IRequest<Guid>;
