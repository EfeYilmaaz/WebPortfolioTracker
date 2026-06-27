using FluentValidation;

namespace WebPortfolioTracker.Application.Features.Transactions.Commands.AddTransaction;

public sealed class AddTransactionCommandValidator : AbstractValidator<AddTransactionCommand>
{
    public AddTransactionCommandValidator()
    {
        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than 0.");

        RuleFor(x => x.PricePerUnit)
            .GreaterThan(0)
            .WithMessage("PricePerUnit must be greater than 0.");

        RuleFor(x => x.PortfolioId)
            .NotEqual(Guid.Empty)
            .WithMessage("PortfolioId cannot be empty.");

        RuleFor(x => x.AssetId)
            .NotEqual(Guid.Empty)
            .WithMessage("AssetId cannot be empty.");
    }
}
