using Application.Features.Auth.Commands;
using Domain.Interfaces;
using Infraestructure.Interfaces;
using MediatR;

namespace Application.Features.Auth.Handlers
{
    public class LoginUserHandler : IRequestHandler<LoginUserCommand, string?>
    {
        private readonly IUnitOfWork _uow;
        private readonly IJwtService _jwt;

        public LoginUserHandler(IUnitOfWork uow, IJwtService jwt)
        {
            _uow = uow;
            _jwt = jwt;
        }

        public async Task<string?> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            var users = await _uow.Users.FindAsync(u => u.UserName == request.UserName);
            var user = users.FirstOrDefault();
            if (user == null) return null;

            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash)) return null;

            return _jwt.GenerateToken(user.Id, user.UserName);
        }
    }
}
