using DaVincNetApi.Contacts.Commands;
using FluentValidation;

namespace DaVincNetApi.Contacts.Validator
{
    public class CreateContactCommandValidator : AbstractValidator<CreateContactCommand>
    {
        public CreateContactCommandValidator()
        {
            RuleFor(x => x.Nome)
                .NotEmpty()
                .WithMessage("Nome é obrigatório")
                .MaximumLength(100)
                .WithMessage("Nome não pode ter mais de 100 caracteres")
                .WithName("nome");

            RuleFor(x => x.Idade)
                .GreaterThan(0)
                .WithMessage("Idade deve ser maior que 0")
                .LessThan(150)
                .WithMessage("Idade deve ser menor que 150")
                .WithName("idade");

            RuleFor(x => x.Telefones)
                .NotEmpty()
                .WithMessage("Pelo menos um telefone é obrigatório")
                .WithName("telefones");

            RuleForEach(x => x.Telefones)
                .SetValidator(new CreateTelefoneDtoValidator());
        }
    }

    public class CreateTelefoneDtoValidator : AbstractValidator<CreateTelefoneDto>
    {
        public CreateTelefoneDtoValidator()
        {
            RuleFor(x => x.Numero)
                .NotEmpty()
                .WithMessage("Número do telefone é obrigatório")
                .MaximumLength(16)
                .WithMessage("Número do telefone não pode ter mais de 16 caracteres")
                .Matches(@"^[\d\(\)\-\s\+]+$")
                .WithMessage("Número do telefone deve conter apenas números, parênteses, hífen, espaços ou +")
                .WithName("numero");
        }
    }
}
