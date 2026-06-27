using MediatR;
using WebPortfolioTracker.Application.Interfaces;
using WebPortfolioTracker.Domain.Entities;

namespace WebPortfolioTracker.Application.Features.Transactions.Commands.AddTransaction;

public sealed class AddTransactionCommandHandler(ITransactionRepository transactionRepository)
    : IRequestHandler<AddTransactionCommand, Guid>
{
    public async Task<Guid> Handle(AddTransactionCommand request, CancellationToken cancellationToken)
    {
        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            Type = request.Type,
            Currency = request.Currency,
            Quantity = request.Quantity,
            PricePerUnit = request.PricePerUnit,
            TotalAmount = request.Quantity * request.PricePerUnit,
            ExecutedAt = DateTime.UtcNow,
            Note = request.Note,
            PortfolioId = request.PortfolioId,
            Portfolio = null!,
            AssetId = request.AssetId,
            Asset = null!,
            CreatedAt = DateTime.UtcNow
        };

        await transactionRepository.AddAsync(transaction);

        return transaction.Id;
    }
}
