using Application.Features.Livros.Commands;
using Domain.Interfaces;
using MediatR;

namespace Application.Features.Livros.Handlers
{
    public class DeleteLivroHandler : IRequestHandler<DeleteLivroCommand, bool>
    {
        private readonly IUnitOfWork _uow;
        public DeleteLivroHandler(IUnitOfWork uow) { _uow = uow; }


        public async Task<bool> Handle(DeleteLivroCommand request, CancellationToken cancellationToken)
        {
            var existing = await _uow.Livros.GetByIdAsync(request.Id);
            if (existing == null) return false;
            _uow.Livros.Remove(existing);
            await _uow.CommitAsync();
            return true;
        }
    }
}
