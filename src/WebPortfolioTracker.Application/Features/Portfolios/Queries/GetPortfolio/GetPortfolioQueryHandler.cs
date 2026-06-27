using MediatR;
using WebPortfolioTracker.Application.DTOs;
using WebPortfolioTracker.Application.Interfaces;

namespace WebPortfolioTracker.Application.Features.Portfolios.Queries.GetPortfolio;

public sealed class GetPortfolioQueryHandler(IPortfolioRepository portfolioRepository, ILivePriceService livePriceService)
    : IRequestHandler<GetPortfolioQuery, PortfolioDto?>
{
    public async Task<PortfolioDto?> Handle(GetPortfolioQuery request, CancellationToken cancellationToken)
    {
        var portfolio = await portfolioRepository.GetByIdAsync(request.Id);

        if (portfolio is null)
            return null;

        var assetDtos = await Task.WhenAll(portfolio.Assets.Select(async a =>
        {
            var currentPrice = await livePriceService.GetPriceAsync(a.Symbol);
            var currentValue = a.Quantity * currentPrice;
            return new AssetDto(a.Id, a.Symbol, a.Name, a.Quantity, a.AverageCost, a.PortfolioId, currentPrice, currentValue);
        }));

        var totalInvestedAmount = portfolio.Assets.Sum(a => a.Quantity * a.AverageCost);
        var currentTotalValue = assetDtos.Sum(a => a.CurrentValue);

        return new PortfolioDto(portfolio.Id, portfolio.Name, portfolio.UserId)
        {
            Assets = assetDtos.ToList(),
            TotalAssetCount = portfolio.Assets.Count,
            TotalInvestedAmount = totalInvestedAmount,
            CurrentTotalValue = currentTotalValue,
            TotalProfitLoss = currentTotalValue - totalInvestedAmount
        };
    }
}
