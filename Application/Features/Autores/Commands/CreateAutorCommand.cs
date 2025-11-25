using MediatR;

namespace Application.Features.Autores.Commands
{
    public record CreateAutorCommand(string NomeAutor) : IRequest<Guid>;
}
