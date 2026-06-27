using WebPortfolioTracker.Domain.Entities;

namespace WebPortfolioTracker.Application.Interfaces;

public interface IJwtProvider
{
    string Generate(User user);
}
