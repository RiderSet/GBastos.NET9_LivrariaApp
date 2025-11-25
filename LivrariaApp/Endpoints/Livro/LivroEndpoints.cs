using Application.Features.Livros.Commands;
using Application.Features.Livros.Queries;
using MediatR;

namespace API.Endpoints.Livro
{
    public static class LivroEndpoints
    {
        public static void MapLivroEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/livros");

            group.MapGet("/", async (IMediator mediator) =>
            {
                var result = await mediator.Send(new GetAllLivrosQuery());
                return Results.Ok(result);
            });


            group.MapGet("/{id:guid}", async (Guid id, IMediator mediator) =>
            {
                var result = await mediator.Send(new GetLivroByIdQuery(id));
                return result is not null ? Results.Ok(result) : Results.NotFound();
            });


            group.MapPost("/", async (CreateLivroCommand cmd, IMediator mediator) =>
            {
                var id = await mediator.Send(cmd);
                return Results.Created($"/livros/{id}", new { id });
            });


            group.MapPut("/{id:guid}", async (Guid id, UpdateLivroCommand cmd, IMediator mediator) =>
            {
                var updated = await mediator.Send(cmd with { Id = id });
                return updated ? Results.NoContent() : Results.NotFound();
            });


            group.MapDelete("/{id:guid}", async (Guid id, IMediator mediator) =>
            {
                var deleted = await mediator.Send(new DeleteLivroCommand(id));
                return deleted ? Results.NoContent() : Results.NotFound();
            });
        }
    }
}
