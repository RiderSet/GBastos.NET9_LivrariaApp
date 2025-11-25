using Application.Features.Livros.Commands;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;

namespace Application.Features.Livros.Handlers
{
    public class UpdateLivroHandler : IRequestHandler<UpdateLivroCommand, bool>
    {
        private readonly IUnitOfWork _uow;
        public UpdateLivroHandler(IUnitOfWork uow) { _uow = uow; }


        public async Task<bool> Handle(UpdateLivroCommand request, CancellationToken cancellationToken)
        {
            var existing = await _uow.Livros.GetByIdAsync(request.Id);
            if (existing == null) return false;


            existing.Titulo = request.Titulo;
            existing.Endereco = request.Endereco;
            existing.GeneroId = request.GeneroId;


            // update authors: simple approach - remove all and re-add
            existing.LivroAutores.Clear();
            if (request.AutorIds is not null)
            {
                foreach (var aid in request.AutorIds.Distinct())
                    existing.LivroAutores.Add(new LivroAutor { AutorId = aid, LivroId = existing.Id });
            }

            _uow.Livros.Update(existing);
            await _uow.CommitAsync();
            return true;
        }
    }
}
