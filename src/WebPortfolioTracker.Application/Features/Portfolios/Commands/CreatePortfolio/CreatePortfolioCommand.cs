using MediatR;

namespace WebPortfolioTracker.Application.Features.Portfolios.Commands.CreatePortfolio;

public record CreatePortfolioCommand(
    string Name,
    string? Description,
    Guid UserId) : IRequest<Guid>;
