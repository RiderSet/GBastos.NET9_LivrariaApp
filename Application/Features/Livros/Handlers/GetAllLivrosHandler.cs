using Application.Features.Livros.Queries;
using Domain.Entities;
using Domain.Interfaces;
using Infraestructure.Interfaces;
using MediatR;

namespace Application.Features.Livros.Handlers
{
    public class GetAllLivrosHandler : IRequestHandler<GetAllLivrosQuery, IEnumerable<Livro>>
    {
        private readonly IUnitOfWork _uow;
        private readonly ICacheService _cache;
        public GetAllLivrosHandler(IUnitOfWork uow, ICacheService cache)
        {
            _uow = uow;
            _cache = cache;
        }


        public async Task<IEnumerable<Livro>> Handle(GetAllLivrosQuery request, CancellationToken cancellationToken)
        {
            const string cacheKey = "livros:all";
            var cached = await _cache.GetAsync<IEnumerable<Livro>>(cacheKey);
            if (cached is not null) return cached;


            var livros = await _uow.Livros.GetAllAsync();
            await _cache.SetAsync(cacheKey, livros, TimeSpan.FromMinutes(5));
            return livros;
        }
    }
}
