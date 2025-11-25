using MediatR;

namespace Application.Features.Livros.Commands
{
    public record DeleteLivroCommand(Guid Id) : IRequest<bool>;
}
