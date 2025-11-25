using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IUnitOfWork
    {
        IRepository<Livro> Livros { get; }
        IRepository<Autor> Autores { get; }
        IRepository<Genero> Generos { get; }
        IRepository<User> Users { get; }
        Task<int> CommitAsync();
    }
}
