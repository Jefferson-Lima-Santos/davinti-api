using DaVincNetApi.Mediator;
using DaVincNetApi.Mediator.Messages;
using DaVincNetApi.Mediator.Notifications;
using DaVincNetApi.Contacts.Entities;
using DaVincNetApi.Contacts.Repositories;
using MediatR;
using Newtonsoft.Json;

namespace DaVincNetApi.Contacts.Commands
{
    public class CreateContactCommand : Command
    {
        [JsonProperty("nome")]
        public string Nome { get; set; }

        [JsonProperty("idade")]
        public int Idade { get; set; }

        [JsonProperty("telefones")]
        public List<CreateTelefoneDto> Telefones { get; set; } = new List<CreateTelefoneDto>();
    }

    public class CreateTelefoneDto
    {
        [JsonProperty("numero")]
        public string Numero { get; set; }
    }

    public class CreateContactCommandHandler : CommandHandler, IRequestHandler<CreateContactCommand, bool>
    {
        private readonly IContactRepository _contactRepository;

        public CreateContactCommandHandler(
            IMediatorHandler mediator,
            INotificationHandler<DomainNotification> notifications,
            IContactRepository contactRepository)
            : base(mediator, notifications)
        {
            _contactRepository = contactRepository;
        }

        public async Task<bool> Handle(CreateContactCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var contactId = await _contactRepository.CreateAsync(new Contact
                {
                    Nome = request.Nome,
                    Idade = request.Idade
                }, cancellationToken);

                foreach (var telefoneDto in request.Telefones)
                {
                    var telefone = new Telefone
                    {
                        IdContato = contactId,
                        Numero = telefoneDto.Numero
                    };

                    await _contactRepository.CreateTelefoneAsync(telefone, cancellationToken);
                }

                return true;
            }
            catch (Exception ex)
            {
                await _mediator.PublishEvent(new DomainNotification("CreateContact", ex.Message), cancellationToken);
                return false;
            }
        }
    }
}
