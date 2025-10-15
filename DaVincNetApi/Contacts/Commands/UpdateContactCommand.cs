using DaVincNetApi.Contacts.Entities;
using DaVincNetApi.Contacts.Repositories;
using DaVincNetApi.Mediator;
using DaVincNetApi.Mediator.Messages;
using DaVincNetApi.Mediator.Notifications;
using MediatR;
using Newtonsoft.Json;

namespace DaVincNetApi.Contacts.Commands
{
    public class UpdateContactCommand : Command
    {
        public Guid Id { get; set; }

        [JsonProperty("nome")]
        public string Nome { get; set; }

        [JsonProperty("idade")]
        public int Idade { get; set; }

        [JsonProperty("telefones")]
        public List<CreateTelefoneDto> Telefones { get; set; } = new List<CreateTelefoneDto>();

        private Contact _contato;
        public Contact GetContato() => _contato;
        public void SetContato(Contact contato) => _contato = contato;
    }

    public class UpdateContactCommandHandler : CommandHandler, IRequestHandler<UpdateContactCommand, bool>
    {
        private readonly IContactRepository _contactRepository;

        public UpdateContactCommandHandler(
            IMediatorHandler mediator,
            INotificationHandler<DomainNotification> notifications,
            IContactRepository contactRepository)
            : base(mediator, notifications)
        {
            _contactRepository = contactRepository;
        }

        public async Task<bool> Handle(UpdateContactCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var existingContact = request.GetContato();
                if (existingContact == null)
                {
                    await _mediator.PublishEvent(new DomainNotification("UpdateContact", "Contato não encontrado para atualização"), cancellationToken);
                    return false;
                }

                existingContact.Nome = request.Nome;
                existingContact.Idade = request.Idade;

                var updated = await _contactRepository.UpdateAsync(existingContact, cancellationToken);
                if (!updated)
                {
                    await _mediator.PublishEvent(new DomainNotification("UpdateContact", "Falha ao atualizar o contato"), cancellationToken);
                    return false;
                }

                await _contactRepository.DeleteTelefonesByContactIdAsync(existingContact.Id, cancellationToken);

                foreach (var telefoneDto in request.Telefones)
                {
                    var telefone = new Telefone
                    {
                        IdContato = existingContact.Id,
                        Numero = telefoneDto.Numero
                    };

                    await _contactRepository.CreateTelefoneAsync(telefone, cancellationToken);
                }

                return true;
            }
            catch (Exception ex)
            {
                await _mediator.PublishEvent(new DomainNotification("UpdateContact", ex.Message), cancellationToken);
                return false;
            }
        }
    }
}
