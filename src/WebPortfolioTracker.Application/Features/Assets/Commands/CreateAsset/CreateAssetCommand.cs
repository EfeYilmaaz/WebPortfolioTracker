using MediatR;

namespace WebPortfolioTracker.Application.Features.Assets.Commands.CreateAsset;

public record CreateAssetCommand(
    string Symbol,
    string Name,
    Guid PortfolioId) : IRequest<Guid>;
