using MediatR;
using WebPortfolioTracker.Application.Interfaces;
using WebPortfolioTracker.Domain.Entities;
using WebPortfolioTracker.Domain.Enums;

namespace WebPortfolioTracker.Application.Features.Assets.Commands.CreateAsset;

public sealed class CreateAssetCommandHandler(IAssetRepository assetRepository)
    : IRequestHandler<CreateAssetCommand, Guid>
{
    public async Task<Guid> Handle(CreateAssetCommand request, CancellationToken cancellationToken)
    {
        var asset = new Asset
        {
            Id = Guid.NewGuid(),
            Symbol = request.Symbol,
            Name = request.Name,
            Type = AssetType.Stock,
            Currency = Currency.USD,
            Quantity = 0,
            AverageCost = 0,
            PortfolioId = request.PortfolioId,
            Portfolio = null!,
            CreatedAt = DateTime.UtcNow
        };

        await assetRepository.AddAsync(asset);

        return asset.Id;
    }
}
