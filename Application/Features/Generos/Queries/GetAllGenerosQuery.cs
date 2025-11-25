using Domain.Entities;
using MediatR;

namespace Application.Features.Generos.Queries
{
    public record GetAllGenerosQuery() : IRequest<IEnumerable<Genero>>;
}
