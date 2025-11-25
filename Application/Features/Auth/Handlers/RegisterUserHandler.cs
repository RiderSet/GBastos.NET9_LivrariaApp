using Application.Features.Auth.Commands;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;

namespace Application.Features.Auth.Handlers
{
    public class RegisterUserHandler : IRequestHandler<RegisterUserCommand, string>
    {
        private readonly IUnitOfWork _uow;
        public RegisterUserHandler(IUnitOfWork uow) { _uow = uow; }


        public async Task<string> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var user = new User
            {
                UserName = request.UserName,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
            };


            await _uow.Users.AddAsync(user);
            await _uow.CommitAsync();
            return user.Id;
        }
    }
}
