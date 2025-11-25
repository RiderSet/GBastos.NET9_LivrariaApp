namespace Domain.Entities
{
    public class Autor
    {
        public Guid Id { get; set; }
        public string NomeAutor { get; set; } = null!;
        public ICollection<LivroAutor> LivroAutores { get; set; } = new List<LivroAutor>();
    }
}
