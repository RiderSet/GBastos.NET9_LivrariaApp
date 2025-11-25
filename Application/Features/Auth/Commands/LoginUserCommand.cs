using MediatR;

namespace Application.Features.Auth.Commands
{
    public record LoginUserCommand(string UserName, string Password) : IRequest<string?>; // retorna o token token
}
