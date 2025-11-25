using Application.Features.Livros.Handlers;
using Application.Features.Livros.Queries;
using Domain.Entities;
using Infraestructure.Interfaces;
using Infraestructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace LivrariaTest;

public class GetAllLivrosHandlerTests
{
    [Fact]
    public async Task GetAllLivrosHandler_ReturnsList()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<CTX>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;


        Genero gen1 = new Genero();
        Genero gen2 = new Genero();

        await using var context = new CTX(options);

        context.Livros.Add(new Livro { Id = Guid.NewGuid(), Titulo = "T1", Endereco = "E1", Genero = gen1 });
        context.Livros.Add(new Livro { Id = Guid.NewGuid(), Titulo = "T2", Endereco = "E2", Genero = gen2 });
        await context.SaveChangesAsync();

        var uow = new UnitOfWork(context);

        var mockCache = new Mock<ICacheService>();

        // Cache retorna vazio → força ir ao banco
        mockCache.Setup(c => c.GetAsync<IEnumerable<Livro>>(It.IsAny<string>()))
                 .ReturnsAsync((IEnumerable<Livro>?)null);

        // Set também deve existir para evitar NullReference no handler
        mockCache.Setup(c => c.SetAsync(
                It.IsAny<string>(),
                It.IsAny<IEnumerable<Livro>>(),
                It.IsAny<TimeSpan>()
        )).Returns(Task.CompletedTask);

        var handler = new GetAllLivrosHandler(uow, mockCache.Object);

        // Act
        var result = await handler.Handle(new GetAllLivrosQuery(), CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Any(), "A lista de livros deveria conter itens.");
        Assert.Equal(2, result.Count());
    }
}