using Application.Features.Generos.Commands;
using Application.Features.Generos.Queries;
using MediatR;

namespace API.Endpoints.Genero
{
    public static class GeneroEndpoints
    {
        public static void MapGeneroEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/generos");


            group.MapGet("/", async (IMediator mediator) =>
            {
                var result = await mediator.Send(new GetAllGenerosQuery());
                return Results.Ok(result);
            });


            group.MapPost("/", async (CreateGeneroCommand cmd, IMediator mediator) =>
            {
                var id = await mediator.Send(cmd);
                return Results.Created($"/generos/{id}", new { id });
            });
        }
    }
}
