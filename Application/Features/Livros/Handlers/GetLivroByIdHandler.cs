using Application.Features.Livros.Queries;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;

namespace Application.Features.Livros.Handlers
{
    public class GetLivroByIdHandler : IRequestHandler<GetLivroByIdQuery, Livro?>
    {
        private readonly IUnitOfWork _uow;
        public GetLivroByIdHandler(IUnitOfWork uow) { _uow = uow; }


        public async Task<Livro?> Handle(GetLivroByIdQuery request, CancellationToken cancellationToken)
        {
            return await _uow.Livros.GetByIdAsync(request.Id);
        }
    }
}
