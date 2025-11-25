using Application.Features.Auth.Commands;
using MediatR;

namespace API.Endpoints.Auth
{
    public static class AuthEndpoints
    {
        public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/auth");


            group.MapPost("/register", async (RegisterUserCommand cmd, IMediator mediator) =>
            {
                var id = await mediator.Send(cmd);
                return Results.Created($"/auth/users/{id}", new { id });
            });


            group.MapPost("/login", async (LoginUserCommand cmd, IMediator mediator) =>
            {
                var token = await mediator.Send(cmd);
                return token is not null ? Results.Ok(new { token }) : Results.Unauthorized();
            });
        }
    }
}
