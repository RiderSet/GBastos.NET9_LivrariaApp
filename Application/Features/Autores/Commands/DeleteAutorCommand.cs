using MediatR;

namespace Application.Features.Autores.Commands
{
    public record DeleteAutorCommand(Guid Id) : IRequest<bool>;
}
