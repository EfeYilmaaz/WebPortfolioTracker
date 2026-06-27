using MediatR;
using WebPortfolioTracker.Application.DTOs;

namespace WebPortfolioTracker.Application.Features.Portfolios.Queries.GetPortfolio;

public record GetPortfolioQuery(Guid Id) : IRequest<PortfolioDto?>;
