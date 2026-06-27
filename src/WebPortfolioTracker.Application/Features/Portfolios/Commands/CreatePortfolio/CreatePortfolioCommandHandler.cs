using MediatR;
using WebPortfolioTracker.Application.Interfaces;
using WebPortfolioTracker.Domain.Entities;

namespace WebPortfolioTracker.Application.Features.Portfolios.Commands.CreatePortfolio;

public sealed class CreatePortfolioCommandHandler(IPortfolioRepository portfolioRepository)
    : IRequestHandler<CreatePortfolioCommand, Guid>
{
    public async Task<Guid> Handle(CreatePortfolioCommand request, CancellationToken cancellationToken)
    {
        var portfolio = new Portfolio
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            UserId = request.UserId,
            User = null!,
            CreatedAt = DateTime.UtcNow
        };

        await portfolioRepository.AddAsync(portfolio);

        return portfolio.Id;
    }
}
