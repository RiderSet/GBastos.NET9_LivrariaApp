using MediatR;

namespace Application.Features.Autores.Queries
{
    public record GetAllAutoresQuery() : IRequest<IEnumerable<AutorListResponse>>;

    public class AutorListResponse
    {
        public Guid Id { get; set; }
        public string NomeAutor { get; set; } = string.Empty;
    }
}
