using Application.Features.Generos.Queries;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;

namespace Application.Features.Generos.Handlers
{
    public class GetAllGenerosHandler : IRequestHandler<GetAllGenerosQuery, IEnumerable<Genero>>
    {
        private readonly IUnitOfWork _uow;
        public GetAllGenerosHandler(IUnitOfWork uow) { _uow = uow; }
        public async Task<IEnumerable<Genero>> Handle(GetAllGenerosQuery request, CancellationToken cancellationToken)
        {
            return await _uow.Generos.GetAllAsync();
        }
    }
}
