using Domain.Entities;
using MediatR;

namespace Application.Features.Livros.Queries
{
    public record GetLivroByIdQuery(Guid Id) : IRequest<Livro?>;
}
