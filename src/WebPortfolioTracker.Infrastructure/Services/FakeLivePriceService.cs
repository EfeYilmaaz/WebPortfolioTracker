using WebPortfolioTracker.Application.Interfaces;

namespace WebPortfolioTracker.Infrastructure.Services;

public class FakeLivePriceService : ILivePriceService
{
    public async Task<decimal> GetPriceAsync(string symbol)
    {
        await Task.Delay(500);

        var price = (decimal)(Random.Shared.NextDouble() * (500.00 - 100.00) + 100.00);
        return Math.Round(price, 2);
    }
}
