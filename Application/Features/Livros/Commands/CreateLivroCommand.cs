using MediatR;

namespace Application.Features.Livros.Commands
{
    public record CreateLivroCommand(string Titulo, string Endereco, Guid? GeneroId, List<Guid>? AutorIds) : IRequest<Guid>;
}
