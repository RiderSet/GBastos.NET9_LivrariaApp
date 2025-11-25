namespace Domain.Entities
{
    public class Livro
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Titulo { get; set; } = null!;
        public string Endereco { get; set; } = null!;
        public string Imagem { get; set; } = null!;

        // armazenamos Genero como relacionamento (FK)
        public Guid? GeneroId { get; set; }
        public Genero? Genero { get; set; }
        public ICollection<LivroAutor> LivroAutores { get; set; } = new List<LivroAutor>();
    }
}
