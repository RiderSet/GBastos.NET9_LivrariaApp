using Application.Features.Livros.Commands;
using FluentValidation;

namespace Application.Features.Livros.Validators
{
    public class CreateLivroValidator : AbstractValidator<CreateLivroCommand>
    {
        public CreateLivroValidator()
        {
            RuleFor(x => x.Titulo).NotEmpty().MaximumLength(250);
            RuleFor(x => x.Endereco).NotEmpty();
        }
    }
}
