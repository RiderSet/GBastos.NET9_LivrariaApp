namespace Domain.Entities
{
    public class LivroAutor
    {
        public Guid LivroId { get; set; }
        public Livro Livro { get; set; } = null!;
        public Guid AutorId { get; set; }
        public Autor Autor { get; set; } = null!;
    }
}
