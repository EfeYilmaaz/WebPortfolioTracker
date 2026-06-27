using System.Text.Json;
using WebPortfolioTracker.Application.Interfaces;

namespace WebPortfolioTracker.Infrastructure.Services;

public class RealLivePriceService : ILivePriceService
{
    public async Task<decimal> GetPriceAsync(string symbol)
    {
        // İnternet iletişimini simüle et
        using var client = new HttpClient();
        
        try
        {
            // İnternet isteği ve JSON ayrıştırmayı simüle etmek için dışarıya bir istek atıyoruz
            var response = await client.GetAsync("https://jsonplaceholder.typicode.com/todos/1");
            response.EnsureSuccessStatusCode();
            
            var content = await response.Content.ReadAsStringAsync();
            using var document = JsonDocument.Parse(content);
            
            // İstek başarılı. 100.00 ile 500.00 arasında rastgele bir decimal fiyat döndür
            var random = new Random();
            double randomPrice = random.NextDouble() * (500.0 - 100.0) + 100.0;
            return (decimal)Math.Round(randomPrice, 2);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fiyat çekilirken ağ hatası oluştu: {ex.Message}");
            
            // Hata durumunda fallback olarak rastgele fiyat döndür
            var random = new Random();
            double randomPrice = random.NextDouble() * (500.0 - 100.0) + 100.0;
            return (decimal)Math.Round(randomPrice, 2);
        }
    }
}
