using Domain.Entities;
using MediatR;

namespace Application.Features.Livros.Queries
{
    public record GetAllLivrosQuery() : IRequest<IEnumerable<Livro>>;
}
