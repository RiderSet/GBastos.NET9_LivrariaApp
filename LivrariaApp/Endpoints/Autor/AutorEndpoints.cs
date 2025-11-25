using Application.Features.Autores.Commands;
using Application.Features.Autores.Queries;
using MediatR;

namespace API.Endpoints.Autor
{
    public static class AutorEndpoints
    {
        public static IEndpointRouteBuilder MapAutorEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapPost("/autores", async (CreateAutorCommand cmd, IMediator mediator) =>
            {
                var result = await mediator.Send(cmd);
                return Results.Created($"/autores/{result}", result);
            });


            app.MapGet("/autores/{id:guid}", async (Guid id, IMediator mediator) =>
            {
                var result = await mediator.Send(new GetAutorByIdQuery(id));
                return result is null ? Results.NotFound() : Results.Ok(result);
            });


            app.MapGet("/autores", async (IMediator mediator) =>
            {
                var result = await mediator.Send(new GetAllAutoresQuery());
                return Results.Ok(result);
            });


            app.MapPut("/autores/{id:guid}", async (Guid id, UpdateAutorCommand cmd, IMediator mediator) =>
            {
                var correctedCmd = new UpdateAutorCommand(id, cmd.NomeAutor);
                var result = await mediator.Send(correctedCmd);
                return result ? Results.Ok() : Results.NotFound();
            });


            app.MapDelete("/autores/{id:guid}", async (Guid id, IMediator mediator) =>
            {
                var result = await mediator.Send(new DeleteAutorCommand(id));
                return result ? Results.NoContent() : Results.NotFound();
            });


            return app;
        }
    }
}

