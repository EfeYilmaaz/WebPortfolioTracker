using MediatR;
using WebPortfolioTracker.Application.DTOs;

namespace WebPortfolioTracker.Application.Features.Transactions.Queries.GetTransactions;

public record GetTransactionsQuery(Guid PortfolioId) : IRequest<List<TransactionDto>>;
