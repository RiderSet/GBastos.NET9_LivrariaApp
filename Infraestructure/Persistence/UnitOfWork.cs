using Domain.Entities;
using Domain.Interfaces;

namespace Infraestructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly CTX _context;
        private EfRepository<Livro>? _livros;
        private EfRepository<Autor>? _autores;
        private EfRepository<Genero>? _generos;
        private EfRepository<User>? _users;


        public UnitOfWork(CTX context) { _context = context; }


        public IRepository<Livro> Livros => _livros ??= new EfRepository<Livro>(_context);
        public IRepository<Autor> Autores => _autores ??= new EfRepository<Autor>(_context);
        public IRepository<Genero> Generos => _generos ??= new EfRepository<Genero>(_context);
        public IRepository<User> Users => _users ??= new EfRepository<User>(_context);


        public async Task<int> CommitAsync() => await _context.SaveChangesAsync();
    }
}
