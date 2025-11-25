using MediatR;

namespace Application.Features.Livros.Commands
{
    public record UpdateLivroCommand(Guid Id, string Titulo, string Endereco, Guid? GeneroId, List<Guid>? AutorIds) : IRequest<bool>;
}
