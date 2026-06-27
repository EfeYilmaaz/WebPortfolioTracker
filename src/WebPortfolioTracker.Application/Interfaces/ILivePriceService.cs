namespace WebPortfolioTracker.Application.Interfaces;

public interface ILivePriceService
{
    Task<decimal> GetPriceAsync(string symbol);
}
