using MediatR;

namespace Application.Features.Auth.Commands
{
    public record RegisterUserCommand(string UserName, string Password) : IRequest<string>;
}
