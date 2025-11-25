using Application.Features.Livros.Commands;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;

namespace Application.Features.Livros.Handlers
{
    public class CreateLivroHandler : IRequestHandler<CreateLivroCommand, Guid>
    {
        private readonly IUnitOfWork _uow;
        public CreateLivroHandler(IUnitOfWork uow) { _uow = uow; }


        public async Task<Guid> Handle(CreateLivroCommand request, CancellationToken cancellationToken)
        {
            var livro = new Livro
            {
                Titulo = request.Titulo,
                Endereco = request.Endereco,
                GeneroId = request.GeneroId
            };


            if (request.AutorIds is not null)
            {
                foreach (var aid in request.AutorIds.Distinct())
                    livro.LivroAutores.Add(new LivroAutor { AutorId = aid, Livro = livro });
            }


            await _uow.Livros.AddAsync(livro);
            await _uow.CommitAsync();


            // invalidate cache
            // (assume a cache service is available via DI if needed)


            return livro.Id;
        }
    }
}
