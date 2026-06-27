using MediatR;
using WebPortfolioTracker.Domain.Enums;

namespace WebPortfolioTracker.Application.Features.Assets.Commands.AddAsset;

public record AddAssetCommand(
    Guid PortfolioId,
    string Symbol,
    string Name,
    AssetType Type,
    Currency Currency,
    decimal Quantity,
    decimal AverageCost) : IRequest<Guid>;
