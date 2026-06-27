using MediatR;
using WebPortfolioTracker.Application.Interfaces;

namespace WebPortfolioTracker.Application.Features.Auth.Commands.Login;

public record LoginCommand(string Email, string Password) : IRequest<string>;

public sealed class LoginCommandHandler(IUserRepository userRepository, IJwtProvider jwtProvider) 
    : IRequestHandler<LoginCommand, string>
{
    public async Task<string> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByEmailAsync(request.Email, cancellationToken);
        
        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            throw new Exception("Hatalı email veya şifre.");
        }

        return jwtProvider.Generate(user!);
    }
}
