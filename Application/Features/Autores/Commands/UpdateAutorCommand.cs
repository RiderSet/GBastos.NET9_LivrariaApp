using MediatR;

namespace Application.Features.Autores.Commands
{
    public record UpdateAutorCommand(Guid Id, string NomeAutor) : IRequest<bool>;
}
