using MediatR;
using WebPortfolioTracker.Application.Interfaces;
using WebPortfolioTracker.Domain.Entities;

namespace WebPortfolioTracker.Application.Features.Auth.Commands.Register;

public record RegisterCommand(string Email, string Password) : IRequest<Guid>;

public sealed class RegisterCommandHandler(IUserRepository userRepository) 
    : IRequestHandler<RegisterCommand, Guid>
{
    public async Task<Guid> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var exists = await userRepository.ExistsByEmailAsync(request.Email, cancellationToken);
        if (exists)
        {
            throw new Exception("Bu email adresi zaten kullanımda.");
        }

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            FullName = request.Email.Split('@')[0], // Varsayılan bir isim ataması
            PasswordHash = passwordHash,
            CreatedAt = DateTime.UtcNow
        };

        await userRepository.AddAsync(user, cancellationToken);

        return user.Id;
    }
}
