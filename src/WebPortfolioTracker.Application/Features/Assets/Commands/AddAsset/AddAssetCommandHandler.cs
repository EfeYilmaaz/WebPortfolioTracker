using MediatR;
using WebPortfolioTracker.Application.Interfaces;
using WebPortfolioTracker.Domain.Entities;

namespace WebPortfolioTracker.Application.Features.Assets.Commands.AddAsset;

public sealed class AddAssetCommandHandler(IAssetRepository assetRepository)
    : IRequestHandler<AddAssetCommand, Guid>
{
    public async Task<Guid> Handle(AddAssetCommand request, CancellationToken cancellationToken)
    {
        var asset = new Asset
        {
            Id = Guid.NewGuid(),
            Symbol = request.Symbol,
            Name = request.Name,
            Type = request.Type,
            Currency = request.Currency,
            Quantity = request.Quantity,
            AverageCost = request.AverageCost,
            PortfolioId = request.PortfolioId,
            Portfolio = null!,
            CreatedAt = DateTime.UtcNow
        };

        await assetRepository.AddAsync(asset);

        return asset.Id;
    }
}
