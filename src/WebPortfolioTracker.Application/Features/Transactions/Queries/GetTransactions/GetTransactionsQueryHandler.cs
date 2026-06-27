using MediatR;
using WebPortfolioTracker.Application.DTOs;
using WebPortfolioTracker.Application.Interfaces;

namespace WebPortfolioTracker.Application.Features.Transactions.Queries.GetTransactions;

public sealed class GetTransactionsQueryHandler(ITransactionRepository transactionRepository)
    : IRequestHandler<GetTransactionsQuery, List<TransactionDto>>
{
    public async Task<List<TransactionDto>> Handle(GetTransactionsQuery request, CancellationToken cancellationToken)
    {
        var transactions = await transactionRepository.GetByPortfolioIdAsync(request.PortfolioId);

        return transactions.Select(t => new TransactionDto(
            t.Id,
            t.Type,
            t.Currency,
            t.Quantity,
            t.PricePerUnit,
            t.TotalAmount,
            t.ExecutedAt,
            t.PortfolioId,
            t.AssetId)).ToList();
    }
}
