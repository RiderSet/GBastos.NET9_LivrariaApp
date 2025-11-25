using MediatR;

namespace Application.Features.Generos.Commands
{
    public record CreateGeneroCommand(string NomeGenero) : IRequest<Guid>;
}
