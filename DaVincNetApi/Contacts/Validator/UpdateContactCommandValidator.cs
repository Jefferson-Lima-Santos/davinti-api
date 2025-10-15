using DaVincNetApi.Contacts.Commands;
using DaVincNetApi.Contacts.Repositories;
using FluentValidation;

namespace DaVincNetApi.Contacts.Validator
{
    public class UpdateContactCommandValidator : AbstractValidator<UpdateContactCommand>
    {
        private readonly IContactRepository _contactRepository;

        public UpdateContactCommandValidator(IContactRepository contactRepository)
        {
            _contactRepository = contactRepository;

            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("ID do contato é obrigatório")
                .WithName("id");

            RuleFor(x => x.Nome)
                .NotEmpty()
                .WithMessage("Nome é obrigatório")
                .MaximumLength(100)
                .WithMessage("Nome não pode ter mais de 100 caracteres")
                .WithName("nome");

            RuleFor(x => x.Idade)
                .GreaterThan(0)
                .WithMessage("Idade deve ser maior que 0")
                .LessThan(999)
                .WithMessage("Idade deve ser menor que 999")
                .WithName("idade");

            RuleFor(x => x.Telefones)
                .NotEmpty()
                .WithMessage("Pelo menos um telefone é obrigatório")
                .WithName("telefones");

            RuleFor(x => x)
                .MustAsync(async (command, cancellationToken) =>
                {
                    if (command.Id == Guid.Empty)
                        return false;

                    var existingContact = await _contactRepository.GetByIdAsync(command.Id, cancellationToken);
                    if (existingContact != null)
                    {
                        command.SetContato(existingContact);
                        return true;
                    }
                    return false;
                })
                .WithMessage("Não foi encontrado o contato para atualização")
                .WithName("id");

            RuleForEach(x => x.Telefones)
                .SetValidator(new CreateTelefoneDtoValidator());
        }
    }
}
