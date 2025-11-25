using Application.Features.Generos.Commands;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;

namespace Application.Features.Generos.Handlers
{
    public class CreateGeneroHandler : IRequestHandler<CreateGeneroCommand, Guid>
    {
        private readonly IUnitOfWork _uow;
        public CreateGeneroHandler(IUnitOfWork uow) { _uow = uow; }


        public async Task<Guid> Handle(CreateGeneroCommand request, CancellationToken cancellationToken)
        {
            var g = new Genero { NomeGenero = request.NomeGenero };
            await _uow.Generos.AddAsync(g);
            await _uow.CommitAsync();
            return g.Id;
        }
    }
}
