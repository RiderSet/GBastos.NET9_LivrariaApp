namespace Domain.Entities
{
    public class Genero
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string NomeGenero { get; set; } = null!;
        public ICollection<Livro> Livros { get; set; } = new List<Livro>();
    }
}
