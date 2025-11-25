using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;

namespace Infraestructure.Persistence
{
    public class CTX : DbContext
    {
        public CTX(DbContextOptions<CTX> options) : base(options) { }


        public DbSet<Livro> Livros { get; set; } = null!;
        public DbSet<Autor> Autores { get; set; } = null!;
        public DbSet<Genero> Generos { get; set; } = null!;
        public DbSet<LivroAutor> LivroAutores { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<LivroAutor>()
            .HasKey(la => new { la.LivroId, la.AutorId });


            modelBuilder.Entity<LivroAutor>()
            .HasOne(la => la.Livro)
            .WithMany(l => l.LivroAutores)
            .HasForeignKey(la => la.LivroId);


            modelBuilder.Entity<LivroAutor>()
            .HasOne(la => la.Autor)
            .WithMany(a => a.LivroAutores)
            .HasForeignKey(la => la.AutorId);


            modelBuilder.Entity<Livro>()
            .HasOne(l => l.Genero)
            .WithMany(g => g.Livros)
            .HasForeignKey(l => l.GeneroId)
            .OnDelete(DeleteBehavior.SetNull);


            modelBuilder.Entity<User>(b => {
                b.HasKey(u => u.Id);
                b.Property(u => u.UserName).IsRequired();
                b.Property(u => u.PasswordHash).IsRequired();
            });
        }
    }
}