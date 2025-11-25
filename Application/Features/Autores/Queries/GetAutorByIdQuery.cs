using MediatR;

namespace Application.Features.Autores.Queries
{
    public record GetAutorByIdQuery(Guid Id) : IRequest<AutorResponse>;

    public class AutorResponse
    {
        public Guid Id { get; set; }
        public string NomeAutor { get; set; } = string.Empty;
    }
}
